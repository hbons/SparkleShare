//   SparkleShare, a collaboration and sharing tool.
//   Copyright (C) 2010  Hylke Bons <hi@planetpeanut.uk>
//
//   This program is free software: you can redistribute it and/or modify
//   it under the terms of the GNU General Public License as published by
//   the Free Software Foundation, either version 3 of the License, or
//   (at your option) any later version.
//
//   This program is distributed in the hope that it will be useful,
//   but WITHOUT ANY WARRANTY; without even the implied warranty of
//   MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//   GNU General Public License for more details.
//
//   You should have received a copy of the GNU General Public License
//   along with this program. If not, see <http://www.gnu.org/licenses/>.

using System;
using Avalonia;
using Avalonia.Labs.Notifications;
using Avalonia.ReactiveUI;
using Avalonia.Platform; 

namespace SparkleShare
{
    internal class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            SparkleShare.Initialize(args);

            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);

#if !__MonoCS__
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
            GC.WaitForPendingFinalizers();
#endif
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .With(new MacOSPlatformOptions
                {
                    ShowInDock = false
                })
                .WithAppNotifications(new AppNotificationOptions
                {
                    AppName = "SparkleShare"
                })
                .WithInterFont()
                .LogToTrace()
                .UseReactiveUI();
    }
}
