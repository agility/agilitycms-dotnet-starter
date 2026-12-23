using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Agility.NET.MVC.Starter.Util.Helpers
{
	public static class PreviewHelpers
	{
		public static bool IsPreviewMode(IHttpContextAccessor httpContextAccessor)
		{
			if (httpContextAccessor.HttpContext == null) return false;

			var httpContext = httpContextAccessor.HttpContext;

			return httpContext.Items["IsPreview"] is bool isPreview && isPreview;
		}

		public static bool IsPreviewMode(HttpContext httpContext)
		{

			return httpContext.Items["IsPreview"] is bool isPreview && isPreview;
		}

		public static void SetPreviewMode(IHttpContextAccessor httpContextAccessor, bool isPreview)
		{
			if (httpContextAccessor.HttpContext == null) return;

			var httpContext = httpContextAccessor.HttpContext;

			httpContext.Items["IsPreview"] = isPreview;
		}

		/// <summary>
		/// Remember preview mode for the next requests. The cookie holds the preview key itself,
		/// so it only turns preview on for someone who arrived with a valid key from Agility CMS.
		/// Over HTTPS it is SameSite=None, Secure and Partitioned, so it is also kept while Agility CMS
		/// shows the site in a frame (a cross-site frame doesn't send or keep a default Lax cookie).
		/// </summary>
		public static void SetPreviewCookie(IHttpContextAccessor httpContextAccessor, string previewKey)
		{
			if (httpContextAccessor.HttpContext == null) return;

			var httpContext = httpContextAccessor.HttpContext;

			var options = new CookieOptions()
			{
				Path = "/"
			};

			if (httpContext.Request.IsHttps)
			{
				options.Secure = true;
				options.SameSite = SameSiteMode.None;
				options.Extensions.Add("Partitioned");
			}

			httpContext.Response.Cookies.Delete(Constants.IsPreviewCookieName);
			httpContext.Response.Cookies.Append(Constants.IsPreviewCookieName, previewKey, options);
		}

		/// <summary>
		/// True when the request's preview cookie holds the current preview key.
		/// </summary>
		public static bool CheckPreviewCookie(IHttpContextAccessor httpContextAccessor, string expectedPreviewKey)
		{
			if (httpContextAccessor.HttpContext == null || string.IsNullOrEmpty(expectedPreviewKey)) return false;

			var cookieValue = httpContextAccessor.HttpContext.Request.Cookies[Constants.IsPreviewCookieName];

			return !string.IsNullOrEmpty(cookieValue) && KeysMatch(cookieValue, expectedPreviewKey);
		}

		/// <summary>
		/// Compares two preview keys in constant time.
		/// </summary>
		public static bool KeysMatch(string given, string expected)
		{
			return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
				System.Text.Encoding.UTF8.GetBytes(given),
				System.Text.Encoding.UTF8.GetBytes(expected));
		}

	}
}