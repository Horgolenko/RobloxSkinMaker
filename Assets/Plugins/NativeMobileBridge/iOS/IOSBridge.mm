#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>

extern UIViewController *UnityGetGLViewController();

@interface IOSBridge : NSObject

+ (void)openURLAsync:(NSString *)urlString;

@end

@implementation IOSBridge

+ (void)openURLAsync:(NSString *)urlString {
    NSURL *url = [NSURL URLWithString:urlString];
    
    if (!url) {
        return;
    }
    
    dispatch_async(dispatch_get_main_queue(), ^{
        UIApplication *application = [UIApplication sharedApplication];
        if ([application canOpenURL:url]) {
            [application openURL:url options:@{} completionHandler:nil];
            // Force Unity app to background after attempting to open URL
            dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(0.5 * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{
                [[UIApplication sharedApplication] performSelector:@selector(suspend)];
            });
        }
    });
}

@end

extern "C" {
    void OpenURLAsync(const char *urlString) {
        [IOSBridge openURLAsync:[NSString stringWithUTF8String:urlString]];
    }
}
