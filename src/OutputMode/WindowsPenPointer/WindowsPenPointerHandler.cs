using System;
using System.Numerics;
using OpenTabletDriver.Plugin.Platform.Pointer;
using VoiDPlugins.Library.PenPointer;
using static VoiDPlugins.Library.PenPointer.PenPointerConstants;

namespace VoiDPlugins.OutputMode
{
    public class WindowsPenPointerHandler : IPenActionHandler, IAbsolutePointer, IPressureHandler, ISynchronousPointer, ITiltHandler, IEraserHandler, IRotationHandler
    {
        private readonly PointerDevice _pointerDevice;
        private bool _inContact;
        private bool _lastContact;
        private bool _dirty;

        public WindowsPenPointerHandler(uint width, uint height)
        {
            _pointerDevice = new PointerDevice(POINTER_INPUT_TYPE.PT_PEN, width, height);
            _inContact = false;
            _lastContact = false;
        }

        public void Flush()
        {
            if (_dirty)
            {
                _pointerDevice.Inject();
                _dirty = false;
            }
        }

        public void Reset()
        {
            _pointerDevice.UnsetPointerFlags(POINTER_FLAGS.INRANGE);
        }

        public void SetPosition(Vector2 pos)
        {
            _dirty = true;
            _pointerDevice.SetPointerFlags(POINTER_FLAGS.INRANGE);

            var _scaledPos = _pointerDevice.UseModernPointer ? pos * HIMETRIC_SCALING_FACTOR : pos;
            _pointerDevice.SetPosition(new POINT((int)Math.Round(_scaledPos.X), (int)Math.Round(_scaledPos.Y)));

            if (_inContact != _lastContact)
            {
                if (_inContact)
                {
                    _pointerDevice.UnsetPointerFlags(POINTER_FLAGS.UP | POINTER_FLAGS.UPDATE);
                    _pointerDevice.SetPointerFlags(POINTER_FLAGS.DOWN);
                    _lastContact = _inContact;
                }
                else
                {
                    _pointerDevice.UnsetPointerFlags(POINTER_FLAGS.DOWN | POINTER_FLAGS.UPDATE);
                    _pointerDevice.SetPointerFlags(POINTER_FLAGS.UP);
                    _lastContact = _inContact;
                }
            }
            else
            {
                _pointerDevice.SetPointerFlags(POINTER_FLAGS.UPDATE);
            }
            _pointerDevice.SetTarget();
        }

        public void SetPressure(float percentage)
        {
            var pressure = (uint)(percentage * 1024);
            if (pressure > 0)
            {
                _pointerDevice.SetPressure(pressure);
                _pointerDevice.SetPointerFlags(POINTER_FLAGS.INCONTACT | POINTER_FLAGS.FIRSTBUTTON);
                _inContact = true;
            }
            else
            {
                _pointerDevice.SetPressure(1);
                _pointerDevice.UnsetPointerFlags(POINTER_FLAGS.INCONTACT | POINTER_FLAGS.FIRSTBUTTON);
                _inContact = false;
            }
        }

        public void SetTilt(Vector2 tilt)
        {
            _pointerDevice.SetTilt(tilt);
        }

        public void SetRotation(float percentage)
        {
            var rotation = (uint)(percentage * 359);
            _pointerDevice.SetRotation(rotation);
        }

        private static PEN_FLAGS GetCode(PenAction button) => button switch
        {
            PenAction.Tip => PEN_FLAGS.NONE, // tip is handled via pressure
            PenAction.Eraser => PEN_FLAGS.ERASER, // eraser is handled via pressure
            PenAction.BarrelButton1 => PEN_FLAGS.BARREL,
            PenAction.BarrelButton2 => PEN_FLAGS.BARREL,
            PenAction.BarrelButton3 => PEN_FLAGS.BARREL,
            _ => PEN_FLAGS.NONE,
        };

        public void Activate(PenAction action)
        {
            _pointerDevice.SetPenFlags(GetCode(action));
        }

        public void Deactivate(PenAction action)
        {
            _pointerDevice.UnsetPenFlags(GetCode(action));
        }

        public void SetEraser(bool isEraser)
        {
            if (isEraser)
            {
                _pointerDevice.SetPenFlags(PEN_FLAGS.INVERTED);
            }
            else
            {
                _pointerDevice.UnsetPenFlags(PEN_FLAGS.INVERTED);
            }
        }
    }
}