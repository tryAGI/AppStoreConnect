
#nullable enable

namespace AppStoreConnect
{
    public partial class SubscriptionsClient
    {


        private static readonly global::AppStoreConnect.EndPointSecurityRequirement s_SubscriptionsGetInstanceSecurityRequirement0 =
            new global::AppStoreConnect.EndPointSecurityRequirement
            {
                Authorizations = new global::AppStoreConnect.EndPointAuthorizationRequirement[]
                {                    new global::AppStoreConnect.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::AppStoreConnect.EndPointSecurityRequirement[] s_SubscriptionsGetInstanceSecurityRequirements =
            new global::AppStoreConnect.EndPointSecurityRequirement[]
            {                s_SubscriptionsGetInstanceSecurityRequirement0,
            };
        partial void PrepareSubscriptionsGetInstanceArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscription>? fieldsSubscriptions,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionLocalization>? fieldsSubscriptionLocalizations,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAppStoreReviewScreenshot>? fieldsSubscriptionAppStoreReviewScreenshots,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionGroup>? fieldsSubscriptionGroups,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionIntroductoryOffer>? fieldsSubscriptionIntroductoryOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPromotionalOffer>? fieldsSubscriptionPromotionalOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionOfferCode>? fieldsSubscriptionOfferCodes,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPrice>? fieldsSubscriptionPrices,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsPromotedPurchase>? fieldsPromotedPurchases,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAvailabilitie>? fieldsSubscriptionAvailabilities,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsWinBackOffer>? fieldsWinBackOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionImage>? fieldsSubscriptionImages,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPlanAvailabilitie>? fieldsSubscriptionPlanAvailabilities,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionVersion>? fieldsSubscriptionVersions,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionOffer>? fieldsRetentionOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionMessage>? fieldsRetentionMessages,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceIncludeItem>? include,
            ref int? limitImages,
            ref int? limitIntroductoryOffers,
            ref int? limitOfferCodes,
            ref int? limitPlanAvailabilities,
            ref int? limitPrices,
            ref int? limitPromotionalOffers,
            ref int? limitRetentionMessageOffers,
            ref int? limitRetentionOffers,
            ref int? limitSubscriptionLocalizations,
            ref int? limitVersions,
            ref int? limitWinBackOffers,
            ref string id);
        partial void PrepareSubscriptionsGetInstanceRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscription>? fieldsSubscriptions,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionLocalization>? fieldsSubscriptionLocalizations,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAppStoreReviewScreenshot>? fieldsSubscriptionAppStoreReviewScreenshots,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionGroup>? fieldsSubscriptionGroups,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionIntroductoryOffer>? fieldsSubscriptionIntroductoryOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPromotionalOffer>? fieldsSubscriptionPromotionalOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionOfferCode>? fieldsSubscriptionOfferCodes,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPrice>? fieldsSubscriptionPrices,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsPromotedPurchase>? fieldsPromotedPurchases,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAvailabilitie>? fieldsSubscriptionAvailabilities,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsWinBackOffer>? fieldsWinBackOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionImage>? fieldsSubscriptionImages,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPlanAvailabilitie>? fieldsSubscriptionPlanAvailabilities,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionVersion>? fieldsSubscriptionVersions,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionOffer>? fieldsRetentionOffers,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionMessage>? fieldsRetentionMessages,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceIncludeItem>? include,
            int? limitImages,
            int? limitIntroductoryOffers,
            int? limitOfferCodes,
            int? limitPlanAvailabilities,
            int? limitPrices,
            int? limitPromotionalOffers,
            int? limitRetentionMessageOffers,
            int? limitRetentionOffers,
            int? limitSubscriptionLocalizations,
            int? limitVersions,
            int? limitWinBackOffers,
            string id);
        partial void ProcessSubscriptionsGetInstanceResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessSubscriptionsGetInstanceResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        ///
        /// </summary>
        /// <param name="fieldsSubscriptions"></param>
        /// <param name="fieldsSubscriptionLocalizations"></param>
        /// <param name="fieldsSubscriptionAppStoreReviewScreenshots"></param>
        /// <param name="fieldsSubscriptionGroups"></param>
        /// <param name="fieldsSubscriptionIntroductoryOffers"></param>
        /// <param name="fieldsSubscriptionPromotionalOffers"></param>
        /// <param name="fieldsSubscriptionOfferCodes"></param>
        /// <param name="fieldsSubscriptionPrices"></param>
        /// <param name="fieldsPromotedPurchases"></param>
        /// <param name="fieldsSubscriptionAvailabilities"></param>
        /// <param name="fieldsWinBackOffers"></param>
        /// <param name="fieldsSubscriptionImages"></param>
        /// <param name="fieldsSubscriptionPlanAvailabilities"></param>
        /// <param name="fieldsSubscriptionVersions"></param>
        /// <param name="fieldsRetentionOffers"></param>
        /// <param name="fieldsRetentionMessages"></param>
        /// <param name="include"></param>
        /// <param name="limitImages"></param>
        /// <param name="limitIntroductoryOffers"></param>
        /// <param name="limitOfferCodes"></param>
        /// <param name="limitPlanAvailabilities"></param>
        /// <param name="limitPrices"></param>
        /// <param name="limitPromotionalOffers"></param>
        /// <param name="limitRetentionMessageOffers"></param>
        /// <param name="limitRetentionOffers"></param>
        /// <param name="limitSubscriptionLocalizations"></param>
        /// <param name="limitVersions"></param>
        /// <param name="limitWinBackOffers"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::AppStoreConnect.SubscriptionResponse> SubscriptionsGetInstanceAsync(
            string id,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscription>? fieldsSubscriptions = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionLocalization>? fieldsSubscriptionLocalizations = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAppStoreReviewScreenshot>? fieldsSubscriptionAppStoreReviewScreenshots = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionGroup>? fieldsSubscriptionGroups = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionIntroductoryOffer>? fieldsSubscriptionIntroductoryOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPromotionalOffer>? fieldsSubscriptionPromotionalOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionOfferCode>? fieldsSubscriptionOfferCodes = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPrice>? fieldsSubscriptionPrices = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsPromotedPurchase>? fieldsPromotedPurchases = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAvailabilitie>? fieldsSubscriptionAvailabilities = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsWinBackOffer>? fieldsWinBackOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionImage>? fieldsSubscriptionImages = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPlanAvailabilitie>? fieldsSubscriptionPlanAvailabilities = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionVersion>? fieldsSubscriptionVersions = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionOffer>? fieldsRetentionOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionMessage>? fieldsRetentionMessages = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceIncludeItem>? include = default,
            int? limitImages = default,
            int? limitIntroductoryOffers = default,
            int? limitOfferCodes = default,
            int? limitPlanAvailabilities = default,
            int? limitPrices = default,
            int? limitPromotionalOffers = default,
            int? limitRetentionMessageOffers = default,
            int? limitRetentionOffers = default,
            int? limitSubscriptionLocalizations = default,
            int? limitVersions = default,
            int? limitWinBackOffers = default,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await SubscriptionsGetInstanceAsResponseAsync(
                id: id,
                fieldsSubscriptions: fieldsSubscriptions,
                fieldsSubscriptionLocalizations: fieldsSubscriptionLocalizations,
                fieldsSubscriptionAppStoreReviewScreenshots: fieldsSubscriptionAppStoreReviewScreenshots,
                fieldsSubscriptionGroups: fieldsSubscriptionGroups,
                fieldsSubscriptionIntroductoryOffers: fieldsSubscriptionIntroductoryOffers,
                fieldsSubscriptionPromotionalOffers: fieldsSubscriptionPromotionalOffers,
                fieldsSubscriptionOfferCodes: fieldsSubscriptionOfferCodes,
                fieldsSubscriptionPrices: fieldsSubscriptionPrices,
                fieldsPromotedPurchases: fieldsPromotedPurchases,
                fieldsSubscriptionAvailabilities: fieldsSubscriptionAvailabilities,
                fieldsWinBackOffers: fieldsWinBackOffers,
                fieldsSubscriptionImages: fieldsSubscriptionImages,
                fieldsSubscriptionPlanAvailabilities: fieldsSubscriptionPlanAvailabilities,
                fieldsSubscriptionVersions: fieldsSubscriptionVersions,
                fieldsRetentionOffers: fieldsRetentionOffers,
                fieldsRetentionMessages: fieldsRetentionMessages,
                include: include,
                limitImages: limitImages,
                limitIntroductoryOffers: limitIntroductoryOffers,
                limitOfferCodes: limitOfferCodes,
                limitPlanAvailabilities: limitPlanAvailabilities,
                limitPrices: limitPrices,
                limitPromotionalOffers: limitPromotionalOffers,
                limitRetentionMessageOffers: limitRetentionMessageOffers,
                limitRetentionOffers: limitRetentionOffers,
                limitSubscriptionLocalizations: limitSubscriptionLocalizations,
                limitVersions: limitVersions,
                limitWinBackOffers: limitWinBackOffers,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="fieldsSubscriptions"></param>
        /// <param name="fieldsSubscriptionLocalizations"></param>
        /// <param name="fieldsSubscriptionAppStoreReviewScreenshots"></param>
        /// <param name="fieldsSubscriptionGroups"></param>
        /// <param name="fieldsSubscriptionIntroductoryOffers"></param>
        /// <param name="fieldsSubscriptionPromotionalOffers"></param>
        /// <param name="fieldsSubscriptionOfferCodes"></param>
        /// <param name="fieldsSubscriptionPrices"></param>
        /// <param name="fieldsPromotedPurchases"></param>
        /// <param name="fieldsSubscriptionAvailabilities"></param>
        /// <param name="fieldsWinBackOffers"></param>
        /// <param name="fieldsSubscriptionImages"></param>
        /// <param name="fieldsSubscriptionPlanAvailabilities"></param>
        /// <param name="fieldsSubscriptionVersions"></param>
        /// <param name="fieldsRetentionOffers"></param>
        /// <param name="fieldsRetentionMessages"></param>
        /// <param name="include"></param>
        /// <param name="limitImages"></param>
        /// <param name="limitIntroductoryOffers"></param>
        /// <param name="limitOfferCodes"></param>
        /// <param name="limitPlanAvailabilities"></param>
        /// <param name="limitPrices"></param>
        /// <param name="limitPromotionalOffers"></param>
        /// <param name="limitRetentionMessageOffers"></param>
        /// <param name="limitRetentionOffers"></param>
        /// <param name="limitSubscriptionLocalizations"></param>
        /// <param name="limitVersions"></param>
        /// <param name="limitWinBackOffers"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AppStoreConnect.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::AppStoreConnect.AutoSDKHttpResponse<global::AppStoreConnect.SubscriptionResponse>> SubscriptionsGetInstanceAsResponseAsync(
            string id,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscription>? fieldsSubscriptions = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionLocalization>? fieldsSubscriptionLocalizations = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAppStoreReviewScreenshot>? fieldsSubscriptionAppStoreReviewScreenshots = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionGroup>? fieldsSubscriptionGroups = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionIntroductoryOffer>? fieldsSubscriptionIntroductoryOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPromotionalOffer>? fieldsSubscriptionPromotionalOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionOfferCode>? fieldsSubscriptionOfferCodes = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPrice>? fieldsSubscriptionPrices = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsPromotedPurchase>? fieldsPromotedPurchases = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionAvailabilitie>? fieldsSubscriptionAvailabilities = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsWinBackOffer>? fieldsWinBackOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionImage>? fieldsSubscriptionImages = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionPlanAvailabilitie>? fieldsSubscriptionPlanAvailabilities = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsSubscriptionVersion>? fieldsSubscriptionVersions = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionOffer>? fieldsRetentionOffers = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceFieldsRetentionMessage>? fieldsRetentionMessages = default,
            global::System.Collections.Generic.IList<global::AppStoreConnect.SubscriptionsGetInstanceIncludeItem>? include = default,
            int? limitImages = default,
            int? limitIntroductoryOffers = default,
            int? limitOfferCodes = default,
            int? limitPlanAvailabilities = default,
            int? limitPrices = default,
            int? limitPromotionalOffers = default,
            int? limitRetentionMessageOffers = default,
            int? limitRetentionOffers = default,
            int? limitSubscriptionLocalizations = default,
            int? limitVersions = default,
            int? limitWinBackOffers = default,
            global::AppStoreConnect.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var JsonSerializerContext = JsonSerializerContextProvider?.Value ??
                global::AppStoreConnect.SourceGenerationContextOperation_F8EE43C97E061B30.Default;
            PrepareArguments(
                client: HttpClient);
            PrepareSubscriptionsGetInstanceArguments(
                httpClient: HttpClient,
                fieldsSubscriptions: fieldsSubscriptions,
                fieldsSubscriptionLocalizations: fieldsSubscriptionLocalizations,
                fieldsSubscriptionAppStoreReviewScreenshots: fieldsSubscriptionAppStoreReviewScreenshots,
                fieldsSubscriptionGroups: fieldsSubscriptionGroups,
                fieldsSubscriptionIntroductoryOffers: fieldsSubscriptionIntroductoryOffers,
                fieldsSubscriptionPromotionalOffers: fieldsSubscriptionPromotionalOffers,
                fieldsSubscriptionOfferCodes: fieldsSubscriptionOfferCodes,
                fieldsSubscriptionPrices: fieldsSubscriptionPrices,
                fieldsPromotedPurchases: fieldsPromotedPurchases,
                fieldsSubscriptionAvailabilities: fieldsSubscriptionAvailabilities,
                fieldsWinBackOffers: fieldsWinBackOffers,
                fieldsSubscriptionImages: fieldsSubscriptionImages,
                fieldsSubscriptionPlanAvailabilities: fieldsSubscriptionPlanAvailabilities,
                fieldsSubscriptionVersions: fieldsSubscriptionVersions,
                fieldsRetentionOffers: fieldsRetentionOffers,
                fieldsRetentionMessages: fieldsRetentionMessages,
                include: include,
                limitImages: ref limitImages,
                limitIntroductoryOffers: ref limitIntroductoryOffers,
                limitOfferCodes: ref limitOfferCodes,
                limitPlanAvailabilities: ref limitPlanAvailabilities,
                limitPrices: ref limitPrices,
                limitPromotionalOffers: ref limitPromotionalOffers,
                limitRetentionMessageOffers: ref limitRetentionMessageOffers,
                limitRetentionOffers: ref limitRetentionOffers,
                limitSubscriptionLocalizations: ref limitSubscriptionLocalizations,
                limitVersions: ref limitVersions,
                limitWinBackOffers: ref limitWinBackOffers,
                id: ref id);


            var __authorizations = global::AppStoreConnect.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SubscriptionsGetInstanceSecurityRequirements,
                operationName: "SubscriptionsGetInstanceAsync");

            using var __timeoutCancellationTokenSource = global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::AppStoreConnect.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::AppStoreConnect.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::AppStoreConnect.PathBuilder(
                                path: $"/v1/subscriptions/{id}",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("fields[subscriptions]", fieldsSubscriptions, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionLocalizations]", fieldsSubscriptionLocalizations, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionAppStoreReviewScreenshots]", fieldsSubscriptionAppStoreReviewScreenshots, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionGroups]", fieldsSubscriptionGroups, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionIntroductoryOffers]", fieldsSubscriptionIntroductoryOffers, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionPromotionalOffers]", fieldsSubscriptionPromotionalOffers, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionOfferCodes]", fieldsSubscriptionOfferCodes, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionPrices]", fieldsSubscriptionPrices, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[promotedPurchases]", fieldsPromotedPurchases, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionAvailabilities]", fieldsSubscriptionAvailabilities, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[winBackOffers]", fieldsWinBackOffers, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionImages]", fieldsSubscriptionImages, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionPlanAvailabilities]", fieldsSubscriptionPlanAvailabilities, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[subscriptionVersions]", fieldsSubscriptionVersions, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[retentionOffers]", fieldsRetentionOffers, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("fields[retentionMessages]", fieldsRetentionMessages, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("include", include, selector: static x => x.ToValueString(), delimiter: ",", explode: false)
                                .AddOptionalParameter("limit[images]", limitImages?.ToString())
                                .AddOptionalParameter("limit[introductoryOffers]", limitIntroductoryOffers?.ToString())
                                .AddOptionalParameter("limit[offerCodes]", limitOfferCodes?.ToString())
                                .AddOptionalParameter("limit[planAvailabilities]", limitPlanAvailabilities?.ToString())
                                .AddOptionalParameter("limit[prices]", limitPrices?.ToString())
                                .AddOptionalParameter("limit[promotionalOffers]", limitPromotionalOffers?.ToString())
                                .AddOptionalParameter("limit[retentionMessageOffers]", limitRetentionMessageOffers?.ToString())
                                .AddOptionalParameter("limit[retentionOffers]", limitRetentionOffers?.ToString())
                                .AddOptionalParameter("limit[subscriptionLocalizations]", limitSubscriptionLocalizations?.ToString())
                                .AddOptionalParameter("limit[versions]", limitVersions?.ToString())
                                .AddOptionalParameter("limit[winBackOffers]", limitWinBackOffers?.ToString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::AppStoreConnect.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::AppStoreConnect.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSubscriptionsGetInstanceRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    fieldsSubscriptions: fieldsSubscriptions,
                    fieldsSubscriptionLocalizations: fieldsSubscriptionLocalizations,
                    fieldsSubscriptionAppStoreReviewScreenshots: fieldsSubscriptionAppStoreReviewScreenshots,
                    fieldsSubscriptionGroups: fieldsSubscriptionGroups,
                    fieldsSubscriptionIntroductoryOffers: fieldsSubscriptionIntroductoryOffers,
                    fieldsSubscriptionPromotionalOffers: fieldsSubscriptionPromotionalOffers,
                    fieldsSubscriptionOfferCodes: fieldsSubscriptionOfferCodes,
                    fieldsSubscriptionPrices: fieldsSubscriptionPrices,
                    fieldsPromotedPurchases: fieldsPromotedPurchases,
                    fieldsSubscriptionAvailabilities: fieldsSubscriptionAvailabilities,
                    fieldsWinBackOffers: fieldsWinBackOffers,
                    fieldsSubscriptionImages: fieldsSubscriptionImages,
                    fieldsSubscriptionPlanAvailabilities: fieldsSubscriptionPlanAvailabilities,
                    fieldsSubscriptionVersions: fieldsSubscriptionVersions,
                    fieldsRetentionOffers: fieldsRetentionOffers,
                    fieldsRetentionMessages: fieldsRetentionMessages,
                    include: include,
                    limitImages: limitImages,
                    limitIntroductoryOffers: limitIntroductoryOffers,
                    limitOfferCodes: limitOfferCodes,
                    limitPlanAvailabilities: limitPlanAvailabilities,
                    limitPrices: limitPrices,
                    limitPromotionalOffers: limitPromotionalOffers,
                    limitRetentionMessageOffers: limitRetentionMessageOffers,
                    limitRetentionOffers: limitRetentionOffers,
                    limitSubscriptionLocalizations: limitSubscriptionLocalizations,
                    limitVersions: limitVersions,
                    limitWinBackOffers: limitWinBackOffers,
                    id: id);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SubscriptionsGetInstance",
                                methodName: "SubscriptionsGetInstanceAsync",
                                pathTemplate: "$\"/v1/subscriptions/{id}\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::AppStoreConnect.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::AppStoreConnect.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SubscriptionsGetInstance",
                                methodName: "SubscriptionsGetInstanceAsync",
                                pathTemplate: "$\"/v1/subscriptions/{id}\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::AppStoreConnect.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::AppStoreConnect.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::AppStoreConnect.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SubscriptionsGetInstance",
                                methodName: "SubscriptionsGetInstanceAsync",
                                pathTemplate: "$\"/v1/subscriptions/{id}\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::AppStoreConnect.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessSubscriptionsGetInstanceResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SubscriptionsGetInstance",
                                methodName: "SubscriptionsGetInstanceAsync",
                                pathTemplate: "$\"/v1/subscriptions/{id}\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::AppStoreConnect.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::AppStoreConnect.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SubscriptionsGetInstance",
                                methodName: "SubscriptionsGetInstanceAsync",
                                pathTemplate: "$\"/v1/subscriptions/{id}\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Parameter error(s)
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::AppStoreConnect.ErrorResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::AppStoreConnect.ApiException<global::AppStoreConnect.ErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unauthorized error(s)
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::AppStoreConnect.ErrorResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::AppStoreConnect.ApiException<global::AppStoreConnect.ErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Forbidden error
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::AppStoreConnect.ErrorResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::AppStoreConnect.ApiException<global::AppStoreConnect.ErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Not found error
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::AppStoreConnect.ErrorResponse? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::AppStoreConnect.ApiException<global::AppStoreConnect.ErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Rate limit exceeded error
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::AppStoreConnect.ErrorResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::AppStoreConnect.ErrorResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::AppStoreConnect.ApiException<global::AppStoreConnect.ErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessSubscriptionsGetInstanceResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::AppStoreConnect.SubscriptionResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::AppStoreConnect.AutoSDKHttpResponse<global::AppStoreConnect.SubscriptionResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::AppStoreConnect.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::AppStoreConnect.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::AppStoreConnect.SubscriptionResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::AppStoreConnect.AutoSDKHttpResponse<global::AppStoreConnect.SubscriptionResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::AppStoreConnect.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::AppStoreConnect.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}