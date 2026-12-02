using UnityEngine;
using System.Collections.Generic;
using System;
using System.Threading;
using System.Runtime.InteropServices;
using WiimoteApi.Internal;

namespace WiimoteApi { 

public class WiimoteManager
{
    private const ushort vendor_id_wiimote = 0x057e;
    private const ushort product_id_wiimote = 0x0306;
    private const ushort product_id_wiimoteplus = 0x0330;

    /// A list of all currently connected Wii Remotes.
    public static List<Wiimote> Wiimotes { get { return _Wiimotes; } }
    private static List<Wiimote> _Wiimotes = new List<Wiimote>();

    /// If true, WiimoteManager and Wiimote will write data reports and other debug
    /// messages to the console.  Any incorrect usages / errors will still be reported.
    public static bool Debug_Messages = false;

    /// The maximum time, in milliseconds, between data report writes.  This prevents
    /// WiimoteApi from attempting to write faster than most bluetooth drivers can handle.
    ///
    /// If you attempt to write at a rate faster than this, the extra write requests will
    /// be queued up and written to the Wii Remote after the delay is up.
    public static int MaxWriteFrequency = 20; // In ms
    private static Queue<WriteQueueData> WriteQueue;

    // ------------- RAW HIDAPI INTERFACE ------------- //

    /// \brief Attempts to find connected Wii Remotes, Wii Remote Pluses or Wii U Pro Controllers
    /// \return If any new remotes were found.
    public static bool FindWiimotes()
    {
        bool ret = _FindWiimotes(WiimoteType.WIIMOTE);
        ret = ret || _FindWiimotes(WiimoteType.WIIMOTEPLUS);
        return ret;
    }

    private const ushort clone_vendor_id = 0x04E8;
    private const ushort clone_product_id = 0x7021;

    private static bool _FindWiimotes(WiimoteType type)
    {
        // Only run once per FindWiimotes() call so we don't duplicate entries across WiimoteType values
        if (type != WiimoteType.WIIMOTE)
        {
            return false;
        }

        IntPtr ptr = HIDapi.hid_enumerate(0, 0);
        IntPtr cur_ptr = ptr;

        if (ptr == IntPtr.Zero)
        {
            Debug.LogWarning("[WiimoteTest] hid_enumerate(0, 0) returned null.");
            return false;
        }

        bool foundNew = false;

        while (cur_ptr != IntPtr.Zero)
        {
            hid_device_info enumerate = (hid_device_info)Marshal.PtrToStructure(cur_ptr, typeof(hid_device_info));

            // Log devices matching your clone's VID or PID (or containing RVL / Nintendo in product string)
            bool matchesCloneId = enumerate.vendor_id == clone_vendor_id && enumerate.product_id == clone_product_id;
            bool matchesName = !string.IsNullOrEmpty(enumerate.product_string) &&
                               (enumerate.product_string.IndexOf("RVL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                enumerate.product_string.IndexOf("Nintendo", StringComparison.OrdinalIgnoreCase) >= 0);

            if (matchesCloneId || matchesName)
            {
                Debug.Log($"[WiimoteTest] VID=0x{enumerate.vendor_id:X4}, PID=0x{enumerate.product_id:X4}, " +
                          $"Product='{enumerate.product_string}', Path='{enumerate.path}'");

                bool alreadyTracked = false;
                foreach (Wiimote existing in _Wiimotes)
                {
                    if (existing.hidapi_path.Equals(enumerate.path))
                    {
                        alreadyTracked = true;
                        break;
                    }
                }

                if (!alreadyTracked)
                {
                    IntPtr handle = HIDapi.hid_open_path(enumerate.path);
                    if (handle == IntPtr.Zero)
                    {
                        Debug.LogWarning($"[WiimoteTest] hid_open_path failed for {enumerate.path}");
                    }
                    else
                    {
                        Wiimote remote = new Wiimote(handle, enumerate.path, WiimoteType.WIIMOTEPLUS);
                        _Wiimotes.Add(remote);
                        foundNew = true;

                        Debug.Log($"[WiimoteTest] Opened handle for {enumerate.product_string}. Sending LED + report mode...");
                        remote.SendPlayerLED(true, false, false, false);
                        remote.SendDataReportMode(InputDataType.REPORT_BUTTONS_ACCEL);
                        remote.SendStatusInfoRequest();
                    }
                }
            }

            cur_ptr = enumerate.next;
        }

        HIDapi.hid_free_enumeration(ptr);
        return foundNew;
    }

    // private static bool _FindWiimotes(WiimoteType type)
    // {
    //     //if (hidapi_wiimote != IntPtr.Zero)
    //     //    HIDapi.hid_close(hidapi_wiimote);
    //
    //     ushort vendor = 0;
    //     ushort product = 0;
    //
    //     if(type == WiimoteType.WIIMOTE) {
    //         vendor = vendor_id_wiimote;
    //         product = product_id_wiimote;
    //     } else if(type == WiimoteType.WIIMOTEPLUS || type == WiimoteType.PROCONTROLLER) {
    //         vendor = vendor_id_wiimote;
    //         product = product_id_wiimoteplus;
    //     }
    //
    //     IntPtr ptr = HIDapi.hid_enumerate(vendor, product);
    //     IntPtr cur_ptr = ptr;
    //
    //     if (ptr == IntPtr.Zero)
    //         return false;
    //
    //     hid_device_info enumerate = (hid_device_info)Marshal.PtrToStructure(ptr, typeof(hid_device_info));
    //
    //     bool found = false;
    //
    //     while(cur_ptr != IntPtr.Zero)
    //     {
    //         Wiimote remote = null;
    //         bool fin = false;
    //         foreach (Wiimote r in Wiimotes)
    //         {
    //             if (fin)
    //                 continue;
    //
    //             if (r.hidapi_path.Equals(enumerate.path))
    //             {
    //                 remote = r;
    //                 fin = true;
    //             }
    //         }
    //         if (remote == null)
    //         {
    //             IntPtr handle = HIDapi.hid_open_path(enumerate.path);
    //
    //             WiimoteType trueType = type;
    //
    //             // Wii U Pro Controllers have the same identifiers as the newer Wii Remote Plus except for product
    //             // string (WHY nintendo...)
    //             if(enumerate.product_string.EndsWith("UC"))
    //                 trueType = WiimoteType.PROCONTROLLER;
    //
    //             remote = new Wiimote(handle, enumerate.path, trueType);
    //
    //             if (Debug_Messages)
    //                 Debug.Log("Found New Remote: " + remote.hidapi_path);
    //
    //             Wiimotes.Add(remote);
    //
    //             remote.SendDataReportMode(InputDataType.REPORT_BUTTONS);
    //             remote.SendStatusInfoRequest();
    //         }
    //
    //         cur_ptr = enumerate.next;
    //         if(cur_ptr != IntPtr.Zero)
    //             enumerate = (hid_device_info)Marshal.PtrToStructure(cur_ptr, typeof(hid_device_info));
    //     }
    //
    //     HIDapi.hid_free_enumeration(ptr);
    //
    //     return found;
    // }

    /// \brief Disables the given \c Wiimote by closing its bluetooth HID connection.  Also removes the remote from Wiimotes
    /// \param remote The remote to cleanup
    public static void Cleanup(Wiimote remote)
    {
        if (remote != null)
		{
			if (remote.hidapi_handle != IntPtr.Zero)
				HIDapi.hid_close (remote.hidapi_handle);

			Wiimotes.Remove (remote);
		}
    }

    /// \return If any Wii Remotes are connected and found by FindWiimote
    public static bool HasWiimote()
    {
        return !(Wiimotes.Count <= 0 || Wiimotes[0] == null || Wiimotes[0].hidapi_handle == IntPtr.Zero);
    }

    /// \brief Sends RAW DATA to the given bluetooth HID device.  This is essentially a wrapper around HIDApi.
    /// \param hidapi_wiimote The HIDApi device handle to write to.
    /// \param data The data to write.
    /// \sa Wiimote::SendWithType(OutputDataType, byte[])
    /// \warning DO NOT use this unless you absolutely need to bypass the given Wiimote communication functions.
    ///          Use the functionality provided by Wiimote instead.
    public static int SendRaw(IntPtr hidapi_wiimote, byte[] data)
    {
        if (hidapi_wiimote == IntPtr.Zero) return -2;

        if (WriteQueue == null)
        {
            WriteQueue = new Queue<WriteQueueData>();
            SendThreadObj = new Thread(new ThreadStart(SendThread));
            SendThreadObj.Start();
        }

        WriteQueueData wqd = new WriteQueueData();
        wqd.pointer = hidapi_wiimote;
        wqd.data = data;
        lock(WriteQueue)
            WriteQueue.Enqueue(wqd);

        return 0; // TODO: Better error handling
    }

    private static Thread SendThreadObj;
    private static void SendThread()
    {
        while (true)
        {
            lock (WriteQueue)
            {
                if (WriteQueue.Count != 0)
                {
                    WriteQueueData wqd = WriteQueue.Dequeue();
                    int res = HIDapi.hid_write(wqd.pointer, wqd.data, new UIntPtr(Convert.ToUInt32(wqd.data.Length)));
                    if (res == -1) Debug.LogError("HidAPI reports error " + res + " on write: " + Marshal.PtrToStringUni(HIDapi.hid_error(wqd.pointer)));
                    else if (Debug_Messages) Debug.Log("Sent " + res + "b: [" + wqd.data[0].ToString("X").PadLeft(2, '0') + "] " + BitConverter.ToString(wqd.data, 1));
                }
            }
            Thread.Sleep(MaxWriteFrequency);
        }
    }

    /// \brief Attempts to recieve RAW DATA to the given bluetooth HID device.  This is essentially a wrapper around HIDApi.
    /// \param hidapi_wiimote The HIDApi device handle to write to.
    /// \param buf The data to write.
    /// \sa Wiimote::ReadWiimoteData()
    /// \warning DO NOT use this unless you absolutely need to bypass the given Wiimote communication functions.
    ///          Use the functionality provided by Wiimote instead.
    public static int RecieveRaw(IntPtr hidapi_wiimote, byte[] buf)
    {
        if (hidapi_wiimote == IntPtr.Zero) return -2;

        HIDapi.hid_set_nonblocking(hidapi_wiimote, 1);
        int res = HIDapi.hid_read(hidapi_wiimote, buf, new UIntPtr(Convert.ToUInt32(buf.Length)));

        return res;
    }

    private class WriteQueueData {
        public IntPtr pointer;
        public byte[] data;
    }
}
} // namespace WiimoteApi