# HomeLabsOne.Endpoint.Drivers.Rtc.Rv3028c7

Endpoint driver for the Micro Crystal RV-3028-C7 real-time clock over I2C.

## Requirements

- Endpoint 0.5.7
- 7-bit I2C address `0x52` by default

## Usage

```csharp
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

```

`Time` transfers all seven clock/calendar registers in one I2C transaction and supports years 2000–2099. No timezone conversion is performed; interpret the value in the application as needed. The property handles either the RTC's 12-hour or 24-hour mode. `UnixTime` accesses the separate unsigned 32-bit Unix counter.

`SetAlarm` matches the specified minute and hour and, by default, the date of the month. Pass `matchWeekday: true` to match the weekday instead. `DisableAlarm` disables alarm comparisons and the alarm interrupt. Status flags remain latched until cleared with `ClearStatusFlags`.

Disposing an instance releases its I2C device; the controller remains available for other devices.

## Endpoint

Designed for embedded development using .NET and Endpoint 0.5.7.