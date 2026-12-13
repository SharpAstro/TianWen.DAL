# SharpAstro.TianWen.DAL

One contract for astronomy cameras, filter wheels and focusers, whoever made them. Every vendor ships its own
native SDK with its own calls, error codes, control numbering and quirks; this package states, once, what a
device can be asked and told, so an application drives a ZWO, QHYCCD, Player One, SVBONY or ToupTek camera with
the same code. It holds interfaces, enums and a few shared helpers only: the vendor wrappers below implement it.

```bash
dotnet add package SharpAstro.TianWen.DAL
```

You rarely add it on its own: each vendor wrapper depends on it, so installing a wrapper brings it in.

## Who implements it

| Package | Devices |
| --- | --- |
| [SharpAstro.ZWOptical.SDK](https://www.nuget.org/packages/SharpAstro.ZWOptical.SDK) | ZWO ASI cameras, EAF focusers, EFW filter wheels |
| [SharpAstro.QHYCCD.SDK](https://www.nuget.org/packages/SharpAstro.QHYCCD.SDK) | QHYCCD cameras |
| [SharpAstro.PlayerOne.SDK](https://www.nuget.org/packages/SharpAstro.PlayerOne.SDK) | Player One cameras |
| [SharpAstro.SVBony.SDK](https://www.nuget.org/packages/SharpAstro.SVBony.SDK) | SVBONY cameras |
| [SharpAstro.ToupTek.SDK](https://www.nuget.org/packages/SharpAstro.ToupTek.SDK) | ToupTek cameras and the brands built on its SDK |

[TianWen](https://github.com/SharpAstro/tianwen), the observatory automation app, is the main consumer: its native
device drivers (`TianWen.Devices.Native`) are written against this contract, one per wrapper.

## Usage

Enumerate a vendor's cameras, open each one, read what the sensor is and a control. The method is written
against the contract alone, so the same code serves every wrapper:

```csharp
using TianWen.DAL;

static void ListCameras<TCamera>(INativeDeviceIterator<TCamera> cameras) where TCamera : ICMOSNativeInterface
{
    foreach (var camera in cameras)
    {
        if (!camera.Open())
        {
            continue;
        }
        try
        {
            Console.WriteLine($"{camera.Name} ({camera.SerialNumber ?? "no serial"}): "
                + $"{camera.MaxWidth} x {camera.MaxHeight}, {camera.PixelSize} um, {camera.BayerPattern}");
            if (camera.TryGetControlRange(CMOSControlType.Gain, out var min, out var max)
                && camera.GetControlValue(CMOSControlType.Gain, out var gain, out _) is CMOSErrorCode.Success)
            {
                Console.WriteLine($"  gain {gain} of {min}..{max}");
            }
        }
        finally
        {
            camera.Close();
        }
    }
}

ListCameras(new SVBony.SDK.DeviceIterator());
ListCameras(new ZWOptical.SDK.DeviceIterator<ZWOptical.SDK.ASICamera2.ASI_CAMERA_INFO>());
```

An exposure follows the same pattern: `SetROIFormat` and `SetControlValue(CMOSControlType.Exposure, ...)`,
`StartLightExposure` (or `StartDarkExposure` on a body with a shutter), poll `GetExposureStatus` until
`ExposureStatus.Success`, then `GetDataAfterExposure` into a buffer sized for the window and `PixelDataFormat`.

## The types

| Type | What it is for |
| --- | --- |
| `INativeDeviceIterator<T>` | Enumerates the connected devices of one kind. |
| `NativeDeviceIteratorBase<T>` | The usual implementation: a wrapper supplies `DeviceCount()` and `GetDeviceInfo(index)`. |
| `INativeDeviceInfo` | A connected device: `ID`, `Name`, `SerialNumber` (null when none is programmed), USB 3, counted `Open`/`Close`, the sensor die (`SensorModel`) and an optional software reset. Filter wheels and focusers implement this alone. |
| `ICMOSNativeInterface` | A camera: what the sensor is (size, bit depth, pixel size, Bayer pattern, effective and overscan areas), what the body can do (cooler, shutter, ST4 port), readout modes, controls, pulse guiding, exposure, region of interest, the frame, and video streaming. |
| `CMOSControlType` | The controls: gain, exposure, black level, white balance, cooler, target temperature, fan, anti-dew heater and the rest. |
| `CMOSErrorCode` | One set of error codes, which each wrapper maps its SDK's codes onto. |
| `ExposureStatus` | Idle, working, success, failed. |
| `BayerPattern` | Monochrome, RGGB, BGGR, GBRG, GRBG; `GetOffsets()` gives the debayer offsets. |
| `PixelDataFormat` | RAW8, RAW16, RGB24, Y8. |
| `GuideDirection` | North, south, east, west on the ST4 port. |
| `SensorModelNames` | Maps a product name to its sensor die: `TryGetSensorModel("ZWO ASI533MC Pro", out var die)` gives `IMX533`. |
| `SharedSessions<TKey>`, `SharedSessions<TKey, TSession>` | One native session per device, shared by every holder: the first `Acquire` opens it, the last `Release` closes it. |
| `PreciseWait` | A blocking wait that ends within about a millisecond, for an SDK whose frame call has to be polled. |
| `Common` | `ParseVersionString`, for an SDK that reports its version as a C string. |

## Implementing it in a vendor wrapper

A wrapper binds the vendor's native library and exposes two things:

- **A device type** (usually a readonly struct) implementing `ICMOSNativeInterface` for a camera, or
  `INativeDeviceInfo` for a wheel or focuser, translating each call to the SDK and each SDK error to a
  `CMOSErrorCode`.
- **An iterator**, a subclass of `NativeDeviceIteratorBase<T>` that counts the devices and reads each one's
  identity, ideally without opening it, so a listing never disturbs a camera a driver holds.

Many members have default implementations that say "not supported" (readout modes, video, white balance range,
device-timed guide pulses, effective and overscan areas, reset). A wrapper overrides the ones its SDK can do,
so a capability the contract gains later never breaks a wrapper that has not been taught it. `Open` and `Close`
are counted: hold the native session in a `SharedSessions` so an enumeration's open and close never close a
session a driver is using.

## Versions

5.0 is the first release under the id `SharpAstro.TianWen.DAL`; up to 4.4 the package was `TianWen.DAL`, now
deprecated in its favour. The assembly and the `TianWen.DAL` namespace kept their names. The vendor wrappers
depend on it: SharpAstro.ZWOptical.SDK 7.0, SharpAstro.QHYCCD.SDK 3.0, SharpAstro.ToupTek.SDK 2.0,
SharpAstro.PlayerOne.SDK 3.15 and SharpAstro.SVBony.SDK 1.17 are the first of each on 5.0.

## Licence

MIT. Source and issues: [github.com/SharpAstro/TianWen.DAL](https://github.com/SharpAstro/TianWen.DAL).
