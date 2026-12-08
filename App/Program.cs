using System.Diagnostics;
using GHIElectronics.Endpoint.Core;
using GHIElectronics.Endpoint.Pins;
using HomeLabsOne.Endpoint.Drivers.Rtc;

I2cController.Initialize( EPDomino24.I2c.I2c6 );

var rtc = new Rv3028c7();

DateTime currentTime = rtc.Time;

Debug.WriteLine( $"Current time: {currentTime}" );

rtc.Time = new DateTime( 2026, 12, 8, 15, 0, 0 );

rtc.SetAlarm( currentTime.AddMinutes( 5 ) );

if( ( rtc.Status & Rv3028c7.StatusFlags.Alarm ) != 0 )
{
	rtc.ClearStatusFlags( Rv3028c7.StatusFlags.Alarm );
}
