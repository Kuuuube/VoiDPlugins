using System;
using OpenTabletDriver.Plugin;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.DependencyInjection;
using OpenTabletDriver.Plugin.Output;
using OpenTabletDriver.Plugin.Platform.Display;
using OpenTabletDriver.Plugin.Platform.Pointer;
using static VoiDPlugins.Library.PenPointer.PenPointerConstants;

namespace VoiDPlugins.OutputMode
{
    [PluginName("Windows Pen Pointer"), SupportedPlatform(PluginPlatform.Windows)]
    public class WindowsPenPointerOutputMode : AbsoluteOutputMode
    {
        private WindowsPenPointerHandler? _pointer;
        private readonly DummyAbsolutePointer _dummyPointer = new();
        private IVirtualScreen? _virtualScreen;

        [Resolved]
        public IServiceProvider ServiceProvider
        {
            set
            {
                _virtualScreen = (IVirtualScreen)value.GetService(typeof(IVirtualScreen))!;
                _pointer = new WindowsPenPointerHandler((uint)(_virtualScreen.Width * HIMETRIC_SCALING_FACTOR), (uint)(_virtualScreen.Height * HIMETRIC_SCALING_FACTOR));
            }
        }

        public override IAbsolutePointer? Pointer
        {
            get
            {
                if (_pointer != null)
                {
                    return _pointer;
                }
                Log.Write("WinPenPointer", "Pointer reference not available, returning dummy");
                return _dummyPointer;
            }
            set { }
        }
    }
}