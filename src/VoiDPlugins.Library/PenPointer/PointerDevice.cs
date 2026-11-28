using System;
using System.Numerics;
using System.Runtime.InteropServices;
using OpenTabletDriver.Plugin;

namespace VoiDPlugins.Library.PenPointer
{
    public class PointerDevice
    {
        private readonly IntPtr _penHandle;
        private readonly POINTER_TYPE_INFO[] pointer;

        /// <summary>
        /// <c>True</c> if the current OS is Windows 11 (<c>>=10.0.22000</c>)
        /// </summary>
        public readonly bool UseModernPointer = Environment.OSVersion.Version.Build >= 22000;

        public PointerDevice(POINTER_INPUT_TYPE pointerType, uint width = 65535, uint height = 65535)
        {
            var _pointerInfo = new POINTER_INFO
            {
                pointerType = pointerType,
                pointerId = 1,
                frameId = 0,
                pointerFlags = POINTER_FLAGS.NONE,
                sourceDevice = new IntPtr(),
                ptPixelLocation = new POINT(),
                ptPixelLocationRaw = new POINT(),
                dwTime = 0,
                historyCount = 0,
                dwKeyStates = 0,
                PerformanceCount = 0,
                ButtonChangeType = POINTER_BUTTON_CHANGE_TYPE.NONE
            };

            var _penInfo = new POINTER_PEN_INFO
            {
                pointerInfo = _pointerInfo,
                pointerFlags = PEN_FLAGS.NONE,
                penMask = PEN_MASK.PRESSURE | PEN_MASK.TILT_X | PEN_MASK.TILT_Y | PEN_MASK.ROTATION,
                pressure = 0, // 0 to 1024
                rotation = 0, // 0 to 359 (degrees clockwise)
                tiltX = 0, // -90 to +90
                tiltY = 0 // -90 to +90
            };

            pointer = new POINTER_TYPE_INFO[]
            {
                new POINTER_TYPE_INFO
                {
                    type = pointerType,
                    penInfo = _penInfo
                }
            };

            var _params = new SYNTHETIC_DEVICE_CREATION_PARAMS
            {
                pointerType = pointerType,
                maxCount = 1,
                feedbackMode = POINTER_FEEDBACK_MODE.INDIRECT,
                deviceWidth = width,
                deviceHeight = height,
                options = SYNTHETIC_DEVICE_CREATION_OPTIONS.SDCO_PHYSICAL_SIZE
            };

            // Retrieve handle to custom pen
            if (UseModernPointer)
            {
                Log.Write("WinPenPointer", "Initialized SyntheticPointerDevice2");
                _penHandle = NativeMethods.CreateSyntheticPointerDevice2(_params);
            }
            else
            {
                Log.Write("WinPenPointer", "Initialized SyntheticPointerDevice");
                _penHandle = NativeMethods.CreateSyntheticPointerDevice(pointerType, 1, POINTER_FEEDBACK_MODE.INDIRECT);
            }
            var err = Marshal.GetLastWin32Error();
            if (err < 0 || _penHandle == IntPtr.Zero)
                throw new Exception("Failed to create handle.");

            // Notify WindowsInk
            ClearPointerFlags(POINTER_FLAGS.NEW);
            Inject();

            // Back to normal state
            ClearPointerFlags(POINTER_FLAGS.PRIMARY);
        }

        public void Inject()
        {
            if (!NativeMethods.InjectSyntheticPointerInput(_penHandle, pointer!, 1))
            {
                throw new Exception($"Input injection failed. Reason: {Marshal.GetLastWin32Error()}");
            }
        }

        public void SetTarget()
        {
            pointer![0].penInfo.pointerInfo.hwndTarget = NativeMethods.GetForegroundWindow();
        }

        public void SetPosition(POINT point)
        {
            if (UseModernPointer)
            {
                pointer![0].penInfo.pointerInfo.ptHimetricLocation = point;
                pointer![0].penInfo.pointerInfo.ptHimetricLocationRaw = point;
            }
            else
            {
                pointer![0].penInfo.pointerInfo.ptPixelLocation = point;
                pointer![0].penInfo.pointerInfo.ptPixelLocationRaw = point;
            }
        }

        public void SetPressure(uint pressure)
        {
            pointer![0].penInfo.pressure = pressure;
        }

        public void SetTilt(Vector2 tilt)
        {
            pointer![0].penInfo.tiltX = (int)tilt.X;
            pointer![0].penInfo.tiltY = (int)tilt.Y;
        }

        public void SetRotation(uint rotation)
        {
            pointer![0].penInfo.rotation = rotation;
        }

        public void SetPointerFlags(POINTER_FLAGS flags)
        {
            pointer![0].penInfo.pointerInfo.pointerFlags |= flags;
        }

        public void UnsetPointerFlags(POINTER_FLAGS flags)
        {
            pointer![0].penInfo.pointerInfo.pointerFlags &= ~flags;
        }

        public void SetPenFlags(PEN_FLAGS flags)
        {
            pointer![0].penInfo.pointerFlags |= flags;
        }

        public void UnsetPenFlags(PEN_FLAGS flags)
        {
            pointer![0].penInfo.pointerFlags &= ~flags;
        }

        public void ClearPointerFlags()
        {
            pointer![0].penInfo.pointerInfo.pointerFlags = 0;
        }

        public void ClearPointerFlags(POINTER_FLAGS flags)
        {
            pointer![0].penInfo.pointerInfo.pointerFlags = flags;
        }
    }
}
