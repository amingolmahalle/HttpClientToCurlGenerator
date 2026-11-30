using HttpClientToCurl.Builder.Concrete.Common;
using HttpClientToCurl.Config;

namespace HttpClientToCurl.Builder.Concrete;

public sealed class HttpGetBuilder : BaseBuilder
{
    public override string CreateCurl(HttpClient httpClient, HttpRequestMessage httpRequestMessage, BaseConfig config)
    {
        return _stringBuilder
            .Initialize(httpRequestMessage.Method)
            .AddAbsoluteUrl(httpClient.BaseAddress?.AbsoluteUri, httpRequestMessage.RequestUri, config?.RedactedQueryParameters)
            .AddHeaders(httpClient, httpRequestMessage, config?.RedactedHeaders, config?.NeedAddDefaultHeaders ?? new BaseConfig().NeedAddDefaultHeaders)?
            .Finalize(config?.EnableCompression ?? new BaseConfig().EnableCompression);
    }

    public override string CreateCurl(HttpRequestMessage httpRequestMessage, Uri baseAddress, BaseConfig config)
    {
        return _stringBuilder
            .Initialize(httpRequestMessage.Method)
            .AddAbsoluteUrl(baseAddress?.AbsoluteUri, httpRequestMessage.RequestUri, config?.RedactedQueryParameters)
            .AddHeaders(httpRequestMessage, config?.RedactedHeaders)?
            .Finalize(config?.EnableCompression ?? new BaseConfig().EnableCompression);
    }
}
