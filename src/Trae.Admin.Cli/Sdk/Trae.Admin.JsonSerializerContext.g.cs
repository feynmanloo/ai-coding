
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete
#pragma warning disable CS3016 // Arrays as attribute arguments is not CLS-compliant

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Trae.Admin.JsonConverters.AddUsersItemRoleJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.AddUsersItemRoleNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestSortByJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestSortByNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestOrderJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestOrderNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.InviteUsersItemRoleJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.InviteUsersItemRoleNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.QuotaGranularityJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.QuotaGranularityNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.QuotaTraeModelQuotaTypeJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.QuotaTraeModelQuotaTypeNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UpdateUsersItemRoleJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UpdateUsersItemRoleNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageCurrencyJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageCurrencyNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemClientJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemClientNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemConsumptionSourceJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemConsumptionSourceNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemSceneJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageDetailItemSceneNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageModelSourceJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageModelSourceNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageModelTypeJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UsageModelTypeNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UserRoleJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UserRoleNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UserStatusJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UserStatusNullableJsonConverter),

            typeof(global::Trae.Admin.JsonConverters.UnixTimestampJsonConverter),
        })]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersItemRole), TypeInfoPropertyName = "AddUsersItemRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AddUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AdminLog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.AdminLogOperator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchCreateDepartmentsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchCreateSuccessItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DepartmentBatchCreateSuccessItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DepartmentBatchFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchCreateDepartmentsItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchCreateDepartmentsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.BatchCreateDepartmentsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchCreateDepartmentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchDeleteDepartmentsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchDeleteDepartmentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DepartmentOperationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetDepartmentsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.Department>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.Department))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetDepartmentsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetDepartmentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.User>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.User))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetUsersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.BatchGetUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateAccessTokenData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateAccessTokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateAccessTokenResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateDepartmentData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateDepartmentRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.CreateDepartmentResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DeleteUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.DeleteUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DeleteUsersFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DeleteUsersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DeleteUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.DepartmentDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetActiveUserCountData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetActiveUserCountResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetCommitAiContributionData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsCommitAiContribution>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsCommitAiContribution))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.TraePagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetCommitAiContributionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetCommitAiContributionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentAiMetricsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentAiMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsDepartmentAiMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentAiMetricsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentAiMetricsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentMcpRankingData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentMcpRanking>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsDepartmentMcpRanking))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentMcpRankingRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentMcpRankingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentModelUsageData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UsageDepartmentModelUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDepartmentModelUsageItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentModelUsageRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentModelUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetDepartmentResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetEnterpriseAiMetricsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsAiMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsAiDailyMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetEnterpriseAiMetricsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetEnterpriseMcpRankingData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsMcpUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetEnterpriseMcpRankingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetRepositoryAiContributionData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsRepositoryAiContribution>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsRepositoryAiContribution))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetRepositoryAiContributionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetRepositoryAiContributionRequestSortBy), TypeInfoPropertyName = "GetRepositoryAiContributionRequestSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetRepositoryAiContributionRequestOrder), TypeInfoPropertyName = "GetRepositoryAiContributionRequestOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetRepositoryAiContributionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserAiMetricsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserAiMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsUserAiMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserAiMetricsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserAiMetricsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserMcpRankingData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserMcpRanking>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsUserMcpRanking))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserMcpRankingRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserMcpRankingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserModelUsageData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UsageUserModelUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageUserModelUsageItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserModelUsageRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.GetUserModelUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersItemRole), TypeInfoPropertyName = "InviteUsersItemRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.InviteUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListAdminLogsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.AdminLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListAdminLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListChildDepartmentsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListChildDepartmentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListOpenApiLogsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.OpenApiLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.OpenApiLog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListOpenApiLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListSessionUsageDetailsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDetailItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListSessionUsageDetailsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListSessionUsageDetailsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListUserUsageDetailsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListUserUsageDetailsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ListUserUsageDetailsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QueryUserUsageQuotaData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QuotaTraeModelQuotaType), TypeInfoPropertyName = "QuotaTraeModelQuotaType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QuotaGranularity), TypeInfoPropertyName = "QuotaGranularity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.QuotaUserUsageQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QuotaUserUsageQuota))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QueryUserUsageQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QueryUserUsageQuotaResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QuotaCustomModelExcessQuota))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.QuotaTraeModelExcessQuota))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ResetUserPasswordsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.ResetUserPasswordsFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ResetUserPasswordsFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ResetUserPasswordsItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ResetUserPasswordsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.ResetUserPasswordsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.ResetUserPasswordsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.SearchDepartmentsData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.SearchDepartmentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.SetUserUsageQuotaData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.SetUserUsageQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.SetUserUsageQuotaResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.StatisticsRepositoryAiMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.TraeErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateDepartmentRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateDepartmentResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersItemRole), TypeInfoPropertyName = "UpdateUsersItemRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UpdateUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageAmount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageCurrency), TypeInfoPropertyName = "UsageCurrency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UsageModelUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageModelUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDetailDepartment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDetailItemClient), TypeInfoPropertyName = "UsageDetailItemClient2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageModelType), TypeInfoPropertyName = "UsageModelType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageModelSource), TypeInfoPropertyName = "UsageModelSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageTokenDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDetailItemConsumptionSource), TypeInfoPropertyName = "UsageDetailItemConsumptionSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageDetailItemScene), TypeInfoPropertyName = "UsageDetailItemScene2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailDepartment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UsageTokenSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UserRole), TypeInfoPropertyName = "UserRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UserStatus), TypeInfoPropertyName = "UserStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Trae.Admin.UserDepartment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Trae.Admin.UserDepartment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.AddUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.AddUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.DepartmentBatchCreateSuccessItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.DepartmentBatchFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.BatchCreateDepartmentsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.Department>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.User>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.DeleteUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsCommitAiContribution>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsDepartmentAiMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsDepartmentMcpRanking>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UsageDepartmentModelUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsAiDailyMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsMcpUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsRepositoryAiContribution>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsUserAiMetrics>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.StatisticsUserMcpRanking>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UsageUserModelUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.InviteUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.InviteUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.AdminLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.OpenApiLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UsageDetailItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.QuotaUserUsageQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.QuotaTraeModelExcessQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.QuotaCustomModelExcessQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.ResetUserPasswordsFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.ResetUserPasswordsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UpdateUsersFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UpdateUsersItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UsageModelUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UsageDetailDepartment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Trae.Admin.UserDepartment>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}