#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>

// Declaration of the Objective-C class IOSBridge
@interface IOSBridge : NSObject

// Declaration of the openURLAsync method without completionHandler
+ (void)openURLAsync:(NSString *)urlString;

@end

// Declaration of the external C function OpenURLAsync without callback parameter
extern "C" {
    void OpenURLAsync(const char *urlString);
}
