namespace HttpClientToCurl.Utility;

internal static class CurlRedactor
{
    private const string RedactedValue = "[REDACTED]";

    internal static string RedactQueryParameters(this string address, string[] redactedQueryParameters)
    {
        if (string.IsNullOrEmpty(address) || redactedQueryParameters is null || redactedQueryParameters.Length == 0)
        {
            return address;
        }

        int queryStartIndex = address.IndexOf('?');

        if (queryStartIndex < 0)
        {
            return address;
        }

        int fragmentStartIndex = address.IndexOf('#', queryStartIndex);

        string urlPart = fragmentStartIndex >= 0 ? address[..fragmentStartIndex] : address;
        string fragmentPart = fragmentStartIndex >= 0 ? address[fragmentStartIndex..] : string.Empty;

        var sensitiveParameters = new HashSet<string>(redactedQueryParameters, StringComparer.OrdinalIgnoreCase);

        string baseAddress = urlPart[..queryStartIndex];
        string queryString = urlPart[(queryStartIndex + 1)..];
        string[] parameters = queryString.Split('&');

        for (int i = 0; i < parameters.Length; i++)
        {
            int equalIndex = parameters[i].IndexOf('=');
            string parameterName = equalIndex >= 0 ? parameters[i][..equalIndex] : parameters[i];

            string decodedParameterName;

            try
            {
                decodedParameterName = Uri.UnescapeDataString(parameterName.Replace("+", " "));
            }
            catch (UriFormatException)
            {
                continue;
            }

            if (sensitiveParameters.Contains(decodedParameterName))
            {
                parameters[i] = parameterName + "=" + RedactedValue;
            }
        }

        return baseAddress + "?" + string.Join("&", parameters) + fragmentPart;
    }
}
