using System.Net;

namespace GymManagementSystem.MailHelpers
{
    public class EmailTemplates
    {
        public static string ResetPassword(string userName, string resetLink)
        {
            var name = WebUtility.HtmlEncode(userName);
            var link = WebUtility.HtmlEncode(resetLink);
            return $"""
                <div style="background:#f3f5f4;padding:32px 0;font-family:Segoe UI,Arial,sans-serif">
                  <div style="max-width:520px;margin:auto;background:#ffffff;border:1px solid #e1e6e3;border-radius:12px;overflow:hidden">
                    <div style="background:#071a15;padding:22px 28px;color:#ffffff;font-size:20px;font-weight:800">GymFlow</div>
                    <div style="padding:28px">
                      <h2 style="margin:0 0 10px;color:#15803d;font-size:22px">Reset your password</h2>
                      <p style="color:#3a4660;line-height:1.6;margin:0 0 22px">Hi {name}, we got a request to reset your password. Click the button below to choose a new one.</p>
                      <a href="{link}" style="display:inline-block;background:#15803d;color:#ffffff;text-decoration:none;padding:12px 24px;border-radius:8px;font-weight:600">Reset Password</a>
                      <p style="color:#68748c;font-size:13px;line-height:1.6;margin:22px 0 0">This link works only once and expires in 2 hours. If you didn't request this, you can ignore this email.</p>
                    </div>
                  </div>
                </div>
                """;
        }
    }
}
