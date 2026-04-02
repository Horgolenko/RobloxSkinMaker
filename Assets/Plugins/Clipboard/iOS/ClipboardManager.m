#import <UIKit/UIKit.h>

void _CopyTextIOS(const char *text)
{
    [UIPasteboard generalPasteboard].string = [NSString stringWithUTF8String:text];
}