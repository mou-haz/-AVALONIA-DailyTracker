using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace DailyTracker.TestDesktop;
using System;
using System.Runtime.InteropServices;

internal enum SetTabPropertiesOption
{
    None = 0,
    UseAppThumbnailAlways = 1,
    UseAppThumbnailWhenActive = 2,
    UseAppPeekAlways = 4,
    UseAppPeekWhenActive = 8,
}

internal enum TaskbarProgressBarStatus
{
    NoProgress = 0,
    Indeterminate = 1,
    Normal = 2,
    Error = 4,
    Paused = 8,
}

internal enum ThumbButtonMask
{
    Bitmap = 1,
    Icon = 2,
    Tooltip = 4,
    THB_FLAGS = 8,
}

[Flags]
internal enum ThumbButtonOptions
{
    Enabled = 0,
    Disabled = 1,
    DismissOnClick = 2,
    NoBackground = 4,
    Hidden = 8,
    NonInteractive = 16, // 0x00000010
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
internal struct ThumbButton
{
    /// <summary>WPARAM value for a THUMBBUTTON being clicked.</summary>
    internal const int Clicked = 6144;
    [MarshalAs(UnmanagedType.U4)]
    internal ThumbButtonMask Mask;
    internal uint Id;
    internal uint Bitmap;
    internal IntPtr Icon;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
    internal string Tip;
    [MarshalAs(UnmanagedType.U4)]
    internal ThumbButtonOptions Flags;
}

public enum HResult
{
    /// <summary>E_NOINTERFACE</summary>
    NoInterface = -2147467262, // 0x80004002
    /// <summary>E_FAIL</summary>
    Fail = -2147467259, // 0x80004005
    /// <summary>TYPE_E_ELEMENTNOTFOUND</summary>
    TypeElementNotFound = -2147319765, // 0x8002802B
    /// <summary>The requested resources is read-only.</summary>
    AccessDenied = -2147287035, // 0x80030005
    /// <summary>NO_OBJECT</summary>
    NoObject = -2147221019, // 0x800401E5
    /// <summary>E_OUTOFMEMORY</summary>
    OutOfMemory = -2147024882, // 0x8007000E
    /// <summary>E_INVALIDARG</summary>
    InvalidArguments = -2147024809, // 0x80070057
    /// <summary>The requested resource is in use</summary>
    ResourceInUse = -2147024726, // 0x800700AA
    /// <summary>E_ELEMENTNOTFOUND</summary>
    ElementNotFound = -2147023728, // 0x80070490
    /// <summary>ERROR_CANCELLED</summary>
    Canceled = -2147023673, // 0x800704C7
    /// <summary>S_OK</summary>
    Ok = 0,
    /// <summary>S_FALSE</summary>
    False = 1,
    /// <summary>Win32 Error code: ERROR_CANCELLED</summary>
    Win32ErrorCanceled = 1223, // 0x000004C7
}

[ComImport,Guid("c43dc798-95d1-4bea-9030-bb99e2983a1a"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ITaskbarList4
{
    [MethodImpl(MethodImplOptions.PreserveSig)]
    void HrInit();

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void AddTab(IntPtr hwnd);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void DeleteTab(IntPtr hwnd);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void ActivateTab(IntPtr hwnd);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetActiveAlt(IntPtr hwnd);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetProgressValue(IntPtr hwnd, ulong ullCompleted, ulong ullTotal);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetProgressState(IntPtr hwnd, TaskbarProgressBarStatus tbpFlags);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void RegisterTab(IntPtr hwndTab, IntPtr hwndMDI);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void UnregisterTab(IntPtr hwndTab);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetTabOrder(IntPtr hwndTab, IntPtr hwndInsertBefore);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetTabActive(IntPtr hwndTab, IntPtr hwndInsertBefore, uint dwReserved);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    HResult ThumbBarAddButtons(IntPtr hwnd, uint cButtons, [MarshalAs(UnmanagedType.LPArray)] ThumbButton[] pButtons);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    HResult ThumbBarUpdateButtons(IntPtr hwnd, uint cButtons, [MarshalAs(UnmanagedType.LPArray)] ThumbButton[] pButtons);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void ThumbBarSetImageList(IntPtr hwnd, IntPtr himl);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetOverlayIcon(IntPtr hwnd, IntPtr hIcon, [MarshalAs(UnmanagedType.LPWStr)] string pszDescription);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetThumbnailTooltip(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string pszTip);

    [MethodImpl(MethodImplOptions.PreserveSig)]
    void SetThumbnailClip(IntPtr hwnd, IntPtr prcClip);

    void SetTabProperties(IntPtr hwndTab, SetTabPropertiesOption stpFlags);
}

public class TaskbarOverlay
{
    // Best practice recommends defining a private object to lock on
    private static readonly object _syncLock = new();

    private static TaskbarOverlay _instance;

    /// <summary>
    /// Represents an instance of the Windows Taskbar
    /// </summary>
    public static TaskbarOverlay Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_syncLock)
                {
                    if (_instance == null)
                    {
                        _instance = new TaskbarOverlay();
                    }
                }
            }

            return _instance;
        }
    }
    
    private IntPtr _ownerHandle = IntPtr.Zero;

    internal IntPtr OwnerHandle
    {
        get
        {
            if (this._ownerHandle == IntPtr.Zero)
            {
                Process currentProcess = Process.GetCurrentProcess();
                if (currentProcess == null || currentProcess.MainWindowHandle == IntPtr.Zero)
                    throw new InvalidOperationException();
                this._ownerHandle = currentProcess.MainWindowHandle;
            }
            return this._ownerHandle;
        }
    }

    /// <summary>
    /// Applies an overlay to a taskbar button of the given window handle to indicate application status or a notification to the user.
    /// </summary>
    /// <param name="windowHandle">The handle of the window whose associated taskbar button receives the overlay. This handle must belong to a calling process associated with the button's application and must be a valid HWND or the call is ignored.</param>
    /// <param name="icon">The overlay icon</param>
    /// <param name="accessibilityText">String that provides an alt text version of the information conveyed by the overlay, for accessibility purposes</param>
    public void SetOverlayIcon(nint hIcon, string accessibilityText) =>
        TaskbarList.Instance.SetOverlayIcon(
            OwnerHandle,
            hIcon,
            accessibilityText);

    internal static class TaskbarList
    {
        private static readonly object _syncLock = new object();

        private static ITaskbarList4? _taskbarList;

        internal static ITaskbarList4 Instance
        {
            get
            {
                if (_taskbarList == null)
                {
                    lock (_syncLock)
                    {
                        if (_taskbarList == null)
                        {
                            _taskbarList = new CTaskbarList() as ITaskbarList4;
                            _taskbarList.HrInit();
                        }
                    }
                }

                return _taskbarList;
            }
        }
    }

    [Guid("56FDF344-FD6D-11d0-958A-006097C9A090"), ClassInterface(ClassInterfaceType.None), ComImport]
    private class CTaskbarList;
}