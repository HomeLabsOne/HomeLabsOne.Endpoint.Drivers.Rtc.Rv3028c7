using System.Diagnostics;
using GHIElectronics.Endpoint.Core;
using GHIElectronics.Endpoint.Pins;
using HomeLabsOne.Endpoint.Drivers.Rtc;

I2cController.Initialize( EPDomino24.I2c.I2c6 );

var rtc = new Rv3028c7();

Debug.WriteLine( $"Current Time: {rtc.Time}" );
