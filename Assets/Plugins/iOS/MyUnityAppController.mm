#import "UnityAppController.h"
#import <AVFoundation/AVFoundation.h>
@interface MyUnityAppController : UnityAppController {}
- (void)setAudioSession;
@end
@implementation MyUnityAppController
- (void)startUnity:(UIApplication *)application {
  NSLog(@"MyUnityAppController startUnity");
  [super startUnity:application]; // Call the super method.
  [self setAudioSession];
}
- (void)setAudioSession {
  NSLog(@"MyUnityAppController Set audio session");
  NSError *error = nil;
  AVAudioSession *audioSession = [AVAudioSession sharedInstance];
  // Set the audio session category to allow playback in silent mode
  [audioSession setCategory:AVAudioSessionCategoryPlayback error:&error];
  // Set the audio session as active
  [audioSession setActive:YES error:&error];
  if (error) {
    NSLog(@"Error setting audio session category: %@", error.localizedDescription);
  }
}
@end
IMPL_APP_CONTROLLER_SUBCLASS(MyUnityAppController)