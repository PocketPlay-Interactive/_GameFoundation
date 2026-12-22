// Native side of GameFoundation Torch.cs (iOS): [DllImport("__Internal")] _TurnOnFlash / _TurnOffFlash.
#import <AVFoundation/AVFoundation.h>

static AVCaptureDevice *TorchDevice()
{
    AVCaptureDevice *device = [AVCaptureDevice defaultDeviceWithMediaType:AVMediaTypeVideo];
    if (device == nil || !device.hasTorch) return nil;
    return device;
}

extern "C" bool _TurnOnFlash()
{
    AVCaptureDevice *device = TorchDevice();
    if (device == nil || ![device isTorchModeSupported:AVCaptureTorchModeOn]) return false;

    NSError *error = nil;
    if (![device lockForConfiguration:&error]) return false;
    BOOL ok = [device setTorchModeOnWithLevel:AVCaptureMaxAvailableTorchLevel error:&error];
    [device unlockForConfiguration];
    return ok;
}

extern "C" void _TurnOffFlash()
{
    AVCaptureDevice *device = TorchDevice();
    if (device == nil || device.torchMode == AVCaptureTorchModeOff) return;

    NSError *error = nil;
    if (![device lockForConfiguration:&error]) return;
    device.torchMode = AVCaptureTorchModeOff;
    [device unlockForConfiguration];
}
