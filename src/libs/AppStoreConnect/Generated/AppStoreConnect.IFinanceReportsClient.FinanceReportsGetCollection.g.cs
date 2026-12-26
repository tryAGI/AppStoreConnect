#nullable enable

namespace AppStoreConnect
{
    public partial interface IFinanceReportsClient
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterVendorNumber"></param>
        /// <param name="filterReportType"></param>
        /// <param name="filterRegionCode"></param>
        /// <param name="filterReportDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> FinanceReportsGetCollectionAsync(
            global::System.Collections.Generic.IList<string> filterVendorNumber,
            global::System.Collections.Generic.IList<global::AppStoreConnect.FinanceReportsGetCollectionFilterReportTypeItem> filterReportType,
            global::System.Collections.Generic.IList<string> filterRegionCode,
            global::System.Collections.Generic.IList<string> filterReportDate,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterVendorNumber"></param>
        /// <param name="filterReportType"></param>
        /// <param name="filterRegionCode"></param>
        /// <param name="filterReportDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> FinanceReportsGetCollectionAsStreamAsync(
            global::System.Collections.Generic.IList<string> filterVendorNumber,
            global::System.Collections.Generic.IList<global::AppStoreConnect.FinanceReportsGetCollectionFilterReportTypeItem> filterReportType,
            global::System.Collections.Generic.IList<string> filterRegionCode,
            global::System.Collections.Generic.IList<string> filterReportDate,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterVendorNumber"></param>
        /// <param name="filterReportType"></param>
        /// <param name="filterRegionCode"></param>
        /// <param name="filterReportDate"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AppStoreConnect.AutoSDKHttpResponse<global::System.IO.Stream>> FinanceReportsGetCollectionAsStreamAsResponseAsync(
            global::System.Collections.Generic.IList<string> filterVendorNumber,
            global::System.Collections.Generic.IList<global::AppStoreConnect.FinanceReportsGetCollectionFilterReportTypeItem> filterReportType,
            global::System.Collections.Generic.IList<string> filterRegionCode,
            global::System.Collections.Generic.IList<string> filterReportDate,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterVendorNumber"></param>
        /// <param name="filterReportType"></param>
        /// <param name="filterRegionCode"></param>
        /// <param name="filterReportDate"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> FinanceReportsGetCollectionWriteToAsync(
            global::System.Collections.Generic.IList<string> filterVendorNumber,
            global::System.Collections.Generic.IList<global::AppStoreConnect.FinanceReportsGetCollectionFilterReportTypeItem> filterReportType,
            global::System.Collections.Generic.IList<string> filterRegionCode,
            global::System.Collections.Generic.IList<string> filterReportDate,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterVendorNumber"></param>
        /// <param name="filterReportType"></param>
        /// <param name="filterRegionCode"></param>
        /// <param name="filterReportDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AppStoreConnect.AutoSDKHttpResponse<byte[]>> FinanceReportsGetCollectionAsResponseAsync(
            global::System.Collections.Generic.IList<string> filterVendorNumber,
            global::System.Collections.Generic.IList<global::AppStoreConnect.FinanceReportsGetCollectionFilterReportTypeItem> filterReportType,
            global::System.Collections.Generic.IList<string> filterRegionCode,
            global::System.Collections.Generic.IList<string> filterReportDate,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}