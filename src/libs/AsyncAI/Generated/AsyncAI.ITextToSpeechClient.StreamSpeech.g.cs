#nullable enable

namespace AsyncAI
{
    public partial interface ITextToSpeechClient
    {
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AsyncAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(

            global::AsyncAI.TextToSpeechRequest request,
            string? version = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AsyncAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> StreamSpeechAsStreamAsync(

            global::AsyncAI.TextToSpeechRequest request,
            string? version = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AsyncAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AsyncAI.AutoSDKHttpResponse<global::System.IO.Stream>> StreamSpeechAsStreamAsResponseAsync(

            global::AsyncAI.TextToSpeechRequest request,
            string? version = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::AsyncAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> StreamSpeechWriteToAsync(

            global::AsyncAI.TextToSpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? version = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AsyncAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AsyncAI.AutoSDKHttpResponse<byte[]>> StreamSpeechAsResponseAsync(

            global::AsyncAI.TextToSpeechRequest request,
            string? version = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to speech stream<br/>
        /// Generates speech from text and streams audio in the response body.
        /// </summary>
        /// <param name="version">
        /// Default Value: v1
        /// </param>
        /// <param name="modelId">
        /// Default Value: async_flash_v1.0
        /// </param>
        /// <param name="transcript"></param>
        /// <param name="voice"></param>
        /// <param name="outputFormat"></param>
        /// <param name="language"></param>
        /// <param name="normalize">
        /// Default Value: false
        /// </param>
        /// <param name="speedControl"></param>
        /// <param name="stability"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(
            string transcript,
            global::AsyncAI.VoiceSelector voice,
            global::AsyncAI.OutputFormat outputFormat,
            string? version = default,
            global::AsyncAI.TextToSpeechRequestModelId modelId = global::AsyncAI.TextToSpeechRequestModelId.AsyncFlashV10,
            global::AsyncAI.LanguageCode? language = default,
            bool? normalize = default,
            double? speedControl = default,
            int? stability = default,
            global::AsyncAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}