
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete
#pragma warning disable CS3016 // Arrays as attribute arguments is not CLS-compliant

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
        })]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterType), TypeInfoPropertyName = "ClientFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ClientFilterDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType), TypeInfoPropertyName = "ClientFilterDataItemVersionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CommonResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorCredential))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorCredentialInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorGatewayConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorGatewayInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorMCPConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorMCPInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport), TypeInfoPropertyName = "ConnectorMCPInputTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicyItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicyScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType), TypeInfoPropertyName = "ConnectorPolicyScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicySummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType), TypeInfoPropertyName = "ConnectorPolicySummaryPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilityScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType), TypeInfoPropertyName = "ConnectorVisibilityScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType), TypeInfoPropertyName = "ConnectorVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseSummaryMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetric))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType), TypeInfoPropertyName = "DashboardResponseSummaryMetricChangeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseCharts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseChartsChart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseChartsChart))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType), TypeInfoPropertyName = "DashboardResponseChartsChartType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseTrends))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseTrendsSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseTrendsSerie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseTrendsSeriePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseTrendsSeriePoint))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseDimension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.MemberFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.MemberFilterType), TypeInfoPropertyName = "MemberFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.PluginFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.PluginFilterType), TypeInfoPropertyName = "PluginFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.TimeRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestTimeRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType), TypeInfoPropertyName = "QueryDashboardActivityRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestActivityOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType), TypeInfoPropertyName = "QueryDashboardCompletionRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType), TypeInfoPropertyName = "QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModels))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType), TypeInfoPropertyName = "QueryDashboardCompletionRequestCompletionOptionsModelsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType), TypeInfoPropertyName = "QueryDashboardDialogRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilities))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType), TypeInfoPropertyName = "QueryDashboardDialogRequestDialogOptionsAbilitiesType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModels))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType), TypeInfoPropertyName = "QueryDashboardDialogRequestDialogOptionsModelsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType), TypeInfoPropertyName = "QueryDashboardGenerationRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType), TypeInfoPropertyName = "QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestPagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder), TypeInfoPropertyName = "QueryDashboardMemberDataRequestMemberOptionsSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType), TypeInfoPropertyName = "CreateConnectorPolicyRequestPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType), TypeInfoPropertyName = "UpdateConnectorPolicyRequestPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryConnectorPolicyPermissionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType), TypeInfoPropertyName = "CreateConnectorRequestAuthType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorCredentialRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorMcpRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleConnectorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType), TypeInfoPropertyName = "SetConnectorVisibilityRequestVisibilityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.BatchToggleConnectorsRequestItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource), TypeInfoPropertyName = "BatchToggleConnectorsRequestItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateExpertCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReorderExpertCategoriesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus), TypeInfoPropertyName = "UploadExpertRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleExpertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus), TypeInfoPropertyName = "UpdateExpertRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus), TypeInfoPropertyName = "UpdateExpertRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType), TypeInfoPropertyName = "SetExpertVisibilityRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.SetExpertVisibilityRequestScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType), TypeInfoPropertyName = "SetExpertVisibilityRequestScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddGroupMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RemoveGroupMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReplaceGroupMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GrantLicenseMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryLicenseMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersRequestMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersRequestMember))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetModelVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope), TypeInfoPropertyName = "SetModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleBuiltinModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope), TypeInfoPropertyName = "SetBuiltinModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateCustomModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope), TypeInfoPropertyName = "CreateCustomModelRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope), TypeInfoPropertyName = "SetCustomModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy), TypeInfoPropertyName = "QueryObservabilityMetricRecordsRequestGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderBy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder), TypeInfoPropertyName = "QueryObservabilityMetricRecordsRequestOrderByOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy), TypeInfoPropertyName = "QueryObservabilityMetricTrendRequestGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity), TypeInfoPropertyName = "QueryObservabilityMetricTrendRequestGranularity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey), TypeInfoPropertyName = "QueryObservabilityMetricTrendRequestFilterKey2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp), TypeInfoPropertyName = "QueryObservabilityMetricTrendRequestFilterOp2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilitySessionsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilitySessionsRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTraceStatsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTraceStatsRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ExportObservabilityTracesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesRequestRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsRequestTimeRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsRequestFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSessionLogSettingsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateSkillCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReorderSkillCategoriesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus), TypeInfoPropertyName = "UploadSkillRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleSkillRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus), TypeInfoPropertyName = "UpdateSkillRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus), TypeInfoPropertyName = "UpdateSkillRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType), TypeInfoPropertyName = "SetSkillVisibilityRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.SetSkillVisibilityRequestScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType), TypeInfoPropertyName = "SetSkillVisibilityRequestScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType), TypeInfoPropertyName = "UpdateUsageDefaultQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType), TypeInfoPropertyName = "UpdateUsageDepartmentQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestTimeRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType), TypeInfoPropertyName = "QueryUsageMemberDetailRequestPrincipalType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberLimitsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus), TypeInfoPropertyName = "QueryUsageMembersRequestAuthStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType), TypeInfoPropertyName = "UpdateUsageMemberQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateEnterpriseUserRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType), TypeInfoPropertyName = "ListConnectorPoliciesPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsSource), TypeInfoPropertyName = "ListConnectorsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsStatus), TypeInfoPropertyName = "ListConnectorsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsSource), TypeInfoPropertyName = "ListExpertsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus), TypeInfoPropertyName = "ListExpertsPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleExpertSource), TypeInfoPropertyName = "ToggleExpertSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource), TypeInfoPropertyName = "SetExpertVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource), TypeInfoPropertyName = "GetExpertVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsSource), TypeInfoPropertyName = "ListModelsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsSource), TypeInfoPropertyName = "ListSkillsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus), TypeInfoPropertyName = "ListSkillsPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleSkillSource), TypeInfoPropertyName = "ToggleSkillSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource), TypeInfoPropertyName = "SetSkillVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource), TypeInfoPropertyName = "GetSkillVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryDashboardActivityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetric))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType), TypeInfoPropertyName = "QueryDashboardActivityResponseDataSummaryMetricChangeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataCharts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChart))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType), TypeInfoPropertyName = "QueryDashboardActivityResponseDataChartsChartType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrends))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSerie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSeriePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSeriePoint))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataDimension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardCompletionResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryDashboardCompletionResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryDashboardDialogResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardGenerationResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryDashboardGenerationResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardMemberDataResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryDashboardMemberDataResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataMember))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataPagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseInfoResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetEnterpriseInfoResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseInfoResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseInfoResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataSso))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataExclusiveInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseLicenseResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetEnterpriseLicenseResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseLicenseResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseLicenseResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetEnterpriseMetricsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseMetricsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<byte[]>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<byte[]>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1Response2>), TypeInfoPropertyName = "AllOfCommonResponseGetEnterpriseMetricsDownloadUrlV1Response22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1Response2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1ResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2>), TypeInfoPropertyName = "AllOfCommonResponseGetEnterpriseMetricsDownloadUrlV2Response22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2ResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorPoliciesResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListConnectorPoliciesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorPoliciesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorPoliciesResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicySummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>), TypeInfoPropertyName = "AllOfCommonResponseCreateConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorPolicyResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorPolicyResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorPolicyResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorPolicyResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryConnectorPolicyPermissionResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListConnectorsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListConnectorsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource), TypeInfoPropertyName = "ListConnectorsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus), TypeInfoPropertyName = "ListConnectorsResponseDataItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>), TypeInfoPropertyName = "AllOfCommonResponseCreateConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorCredentialResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorCredentialResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorCredentialResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateConnectorCredentialResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorGatewayResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorGatewayResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorGatewayResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorMcpResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorMcpResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorMcpResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateConnectorMcpResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorMcpResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>), TypeInfoPropertyName = "AllOfCommonResponseToggleConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleConnectorResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleConnectorResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorVisibilityResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType), TypeInfoPropertyName = "GetConnectorVisibilityResponseDataVisibilityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>), TypeInfoPropertyName = "AllOfCommonResponseSetConnectorVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetConnectorVisibilityResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetConnectorVisibilityResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseBatchToggleConnectorsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.BatchToggleConnectorsResponseDataFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsResponseDataFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetConnectorOauthRedirectUrlResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource), TypeInfoPropertyName = "GetConnectorOauthRedirectUrlResponseDataSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertCategoriesResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListExpertCategoriesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertCategoriesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertCategoriesResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListExpertCategoriesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertCategoriesResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateExpertCategoryResponse2>), TypeInfoPropertyName = "AllOfCommonResponseCreateExpertCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateExpertCategoryResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateExpertCategoryResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertCategoryResponse2>), TypeInfoPropertyName = "AllOfCommonResponseDeleteExpertCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteExpertCategoryResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteExpertCategoryResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListExpertsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListExpertsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource), TypeInfoPropertyName = "ListExpertsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus), TypeInfoPropertyName = "ListExpertsResponseDataItemPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType), TypeInfoPropertyName = "ListExpertsResponseDataItemVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUploadExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertResponseDataZip))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus), TypeInfoPropertyName = "GetExpertResponseDataPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus), TypeInfoPropertyName = "GetExpertResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertResponse2>), TypeInfoPropertyName = "AllOfCommonResponseDeleteExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteExpertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteExpertResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DeleteExpertResponseDataOrphanPolicie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteExpertResponseDataOrphanPolicie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertResponseDataZip))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertVisibilityResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetExpertVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType), TypeInfoPropertyName = "GetExpertVisibilityResponseDataType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetExpertVisibilityResponseDataScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListGroupsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListGroupsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetGroupResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetGroupResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetGroupResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetGroupResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListGroupMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListGroupMembersResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseAddGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddGroupMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddGroupMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RemoveGroupMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseRemoveGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RemoveGroupMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RemoveGroupMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ReplaceGroupMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseReplaceGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReplaceGroupMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReplaceGroupMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ReplaceGroupMembersResponseDataFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ReplaceGroupMembersResponseDataFailedItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGrantLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GrantLicenseMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GrantLicenseMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryLicenseMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryLicenseMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryLicenseMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryLicenseMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryLicenseMembersResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RevokeLicenseMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseRevokeLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataSuccessListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataSuccessListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode), TypeInfoPropertyName = "RevokeLicenseMembersResponseDataFailedListItemCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetLicenseOverviewResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetLicenseOverviewResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetLicenseOverviewResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetLicenseOverviewResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListOpenApiMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListOpenApiMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListOpenApiMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListOpenApiMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListOpenApiMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListOpenApiMembersResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseAddOpenApiMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataSuccessListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataSuccessListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode), TypeInfoPropertyName = "AddOpenApiMembersResponseDataFailedListItemCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListModelsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource), TypeInfoPropertyName = "ListModelsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope), TypeInfoPropertyName = "ListModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetModelResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponseDataSource), TypeInfoPropertyName = "GetModelResponseDataSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponseDataScope), TypeInfoPropertyName = "GetModelResponseDataScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListAvailableModelsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListAvailableModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListAvailableModelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListAvailableModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType), TypeInfoPropertyName = "ListAvailableModelsResponseDataItemModelType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListBuiltinModelsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListBuiltinModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope), TypeInfoPropertyName = "ListBuiltinModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListCustomModelsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListCustomModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListCustomModelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListCustomModelsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListCustomModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope), TypeInfoPropertyName = "ListCustomModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>), TypeInfoPropertyName = "AllOfCommonResponseCreateCustomModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateCustomModelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateCustomModelResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetCustomModelResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetCustomModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetCustomModelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetCustomModelResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope), TypeInfoPropertyName = "GetCustomModelResponseDataScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilityMetricRecordsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecordField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecordField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilityMetricSummaryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilityMetricTrendResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLine>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLine))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLinePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLinePoint))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilitySessionsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilitySessionsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilitySessionsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilitySessionsResponseDataRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilityTraceStatsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetObservabilityTraceDetailResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus), TypeInfoPropertyName = "GetObservabilityTraceDetailResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpan>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpan))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind), TypeInfoPropertyName = "GetObservabilityTraceDetailResponseDataSpanKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus), TypeInfoPropertyName = "GetObservabilityTraceDetailResponseDataSpanStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind), TypeInfoPropertyName = "GetObservabilityTraceDetailResponseDataSpanPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanEvent))]
    internal sealed partial class SourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
        })]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryObservabilityTracesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordInputIo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus), TypeInfoPropertyName = "QueryObservabilityTracesResponseDataRecordStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetResourcesOverviewResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType), TypeInfoPropertyName = "GetResourcesOverviewResponseDataItemResourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType), TypeInfoPropertyName = "GetResourcesOverviewResponseDataItemSourceSourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemUpcomingSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemUpcomingSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetSessionLogResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSessionLogResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSessionLogResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQuerySessionLogsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QuerySessionLogsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QuerySessionLogsResponseDataRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogSettingsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetSessionLogSettingsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSessionLogSettingsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSessionLogSettingsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillCategoriesResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListSkillCategoriesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillCategoriesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillCategoriesResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListSkillCategoriesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillCategoriesResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateSkillCategoryResponse2>), TypeInfoPropertyName = "AllOfCommonResponseCreateSkillCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateSkillCategoryResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateSkillCategoryResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillCategoryResponse2>), TypeInfoPropertyName = "AllOfCommonResponseDeleteSkillCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteSkillCategoryResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteSkillCategoryResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseListSkillsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListSkillsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource), TypeInfoPropertyName = "ListSkillsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus), TypeInfoPropertyName = "ListSkillsResponseDataItemPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType), TypeInfoPropertyName = "ListSkillsResponseDataItemVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUploadSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillResponseDataZip))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus), TypeInfoPropertyName = "GetSkillResponseDataPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus), TypeInfoPropertyName = "GetSkillResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillResponse2>), TypeInfoPropertyName = "AllOfCommonResponseDeleteSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteSkillResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteSkillResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DeleteSkillResponseDataOrphanPolicie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteSkillResponseDataOrphanPolicie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateSkillResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillResponseDataZip))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillVisibilityResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetSkillVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType), TypeInfoPropertyName = "GetSkillVisibilityResponseDataType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetSkillVisibilityResponseDataScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetUsageDefaultQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode), TypeInfoPropertyName = "GetUsageDefaultQuotaResponseDataCycleMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateUsageDepartmentQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryUsageMemberDetailResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemDepartmentInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType), TypeInfoPropertyName = "QueryUsageMemberDetailResponseDataItemPrincipalType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(float))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryUsageMemberLimitsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMembersResponse2>), TypeInfoPropertyName = "AllOfCommonResponseQueryUsageMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus), TypeInfoPropertyName = "QueryUsageMembersResponseDataItemAuthStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>), TypeInfoPropertyName = "AllOfCommonResponseUpdateUsageMemberQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2>), TypeInfoPropertyName = "AllOfCommonResponseGetUsageQuotaCycleResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode), TypeInfoPropertyName = "GetUsageQuotaCycleResponseDataCycleMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListEnterpriseUsersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListEnterpriseUsersResponseData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUser>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUser))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUserRole>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUserRole))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DeleteEnterpriseUserResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateEnterpriseUserResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterType?), TypeInfoPropertyName = "NullableClientFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType?), TypeInfoPropertyName = "NullableClientFilterDataItemVersionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport?), TypeInfoPropertyName = "NullableConnectorMCPInputTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType?), TypeInfoPropertyName = "NullableConnectorPolicyScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType?), TypeInfoPropertyName = "NullableConnectorPolicySummaryPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType?), TypeInfoPropertyName = "NullableConnectorVisibilityScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType?), TypeInfoPropertyName = "NullableConnectorVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType?), TypeInfoPropertyName = "NullableDashboardResponseSummaryMetricChangeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType?), TypeInfoPropertyName = "NullableDashboardResponseChartsChartType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.MemberFilterType?), TypeInfoPropertyName = "NullableMemberFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.PluginFilterType?), TypeInfoPropertyName = "NullablePluginFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType?), TypeInfoPropertyName = "NullableQueryDashboardActivityRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType?), TypeInfoPropertyName = "NullableQueryDashboardCompletionRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType?), TypeInfoPropertyName = "NullableQueryDashboardCompletionRequestCompletionOptionsLanguageFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType?), TypeInfoPropertyName = "NullableQueryDashboardCompletionRequestCompletionOptionsModelsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType?), TypeInfoPropertyName = "NullableQueryDashboardDialogRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType?), TypeInfoPropertyName = "NullableQueryDashboardDialogRequestDialogOptionsAbilitiesType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType?), TypeInfoPropertyName = "NullableQueryDashboardDialogRequestDialogOptionsModelsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType?), TypeInfoPropertyName = "NullableQueryDashboardGenerationRequestViewType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType?), TypeInfoPropertyName = "NullableQueryDashboardGenerationRequestGenerationOptionsLanguageFilterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder?), TypeInfoPropertyName = "NullableQueryDashboardMemberDataRequestMemberOptionsSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType?), TypeInfoPropertyName = "NullableCreateConnectorPolicyRequestPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType?), TypeInfoPropertyName = "NullableUpdateConnectorPolicyRequestPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType?), TypeInfoPropertyName = "NullableCreateConnectorRequestAuthType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType?), TypeInfoPropertyName = "NullableSetConnectorVisibilityRequestVisibilityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource?), TypeInfoPropertyName = "NullableBatchToggleConnectorsRequestItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus?), TypeInfoPropertyName = "NullableUploadExpertRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus?), TypeInfoPropertyName = "NullableUpdateExpertRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus?), TypeInfoPropertyName = "NullableUpdateExpertRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType?), TypeInfoPropertyName = "NullableSetExpertVisibilityRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType?), TypeInfoPropertyName = "NullableSetExpertVisibilityRequestScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope?), TypeInfoPropertyName = "NullableSetModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope?), TypeInfoPropertyName = "NullableSetBuiltinModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope?), TypeInfoPropertyName = "NullableCreateCustomModelRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope?), TypeInfoPropertyName = "NullableSetCustomModelVisibilityRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy?), TypeInfoPropertyName = "NullableQueryObservabilityMetricRecordsRequestGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder?), TypeInfoPropertyName = "NullableQueryObservabilityMetricRecordsRequestOrderByOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy?), TypeInfoPropertyName = "NullableQueryObservabilityMetricTrendRequestGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity?), TypeInfoPropertyName = "NullableQueryObservabilityMetricTrendRequestGranularity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey?), TypeInfoPropertyName = "NullableQueryObservabilityMetricTrendRequestFilterKey2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp?), TypeInfoPropertyName = "NullableQueryObservabilityMetricTrendRequestFilterOp2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus?), TypeInfoPropertyName = "NullableUploadSkillRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus?), TypeInfoPropertyName = "NullableUpdateSkillRequestPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus?), TypeInfoPropertyName = "NullableUpdateSkillRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType?), TypeInfoPropertyName = "NullableSetSkillVisibilityRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType?), TypeInfoPropertyName = "NullableSetSkillVisibilityRequestScopeScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType?), TypeInfoPropertyName = "NullableUpdateUsageDefaultQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType?), TypeInfoPropertyName = "NullableUpdateUsageDepartmentQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType?), TypeInfoPropertyName = "NullableQueryUsageMemberDetailRequestPrincipalType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus?), TypeInfoPropertyName = "NullableQueryUsageMembersRequestAuthStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType?), TypeInfoPropertyName = "NullableUpdateUsageMemberQuotaRequestLimitType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType?), TypeInfoPropertyName = "NullableListConnectorPoliciesPolicyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsSource?), TypeInfoPropertyName = "NullableListConnectorsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsStatus?), TypeInfoPropertyName = "NullableListConnectorsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsSource?), TypeInfoPropertyName = "NullableListExpertsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus?), TypeInfoPropertyName = "NullableListExpertsPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleExpertSource?), TypeInfoPropertyName = "NullableToggleExpertSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource?), TypeInfoPropertyName = "NullableSetExpertVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource?), TypeInfoPropertyName = "NullableGetExpertVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsSource?), TypeInfoPropertyName = "NullableListModelsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsSource?), TypeInfoPropertyName = "NullableListSkillsSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus?), TypeInfoPropertyName = "NullableListSkillsPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ToggleSkillSource?), TypeInfoPropertyName = "NullableToggleSkillSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource?), TypeInfoPropertyName = "NullableSetSkillVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource?), TypeInfoPropertyName = "NullableGetSkillVisibilitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryDashboardActivityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType?), TypeInfoPropertyName = "NullableQueryDashboardActivityResponseDataSummaryMetricChangeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType?), TypeInfoPropertyName = "NullableQueryDashboardActivityResponseDataChartsChartType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardCompletionResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryDashboardCompletionResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryDashboardDialogResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardGenerationResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryDashboardGenerationResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardMemberDataResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryDashboardMemberDataResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseInfoResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetEnterpriseInfoResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseLicenseResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetEnterpriseLicenseResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetEnterpriseMetricsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1Response2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetEnterpriseMetricsDownloadUrlV1Response22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetEnterpriseMetricsDownloadUrlV2Response22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorPoliciesResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListConnectorPoliciesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseCreateConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorPolicyResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateConnectorPolicyResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryConnectorPolicyPermissionResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListConnectorsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource?), TypeInfoPropertyName = "NullableListConnectorsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus?), TypeInfoPropertyName = "NullableListConnectorsResponseDataItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseCreateConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorCredentialResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorCredentialResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateConnectorCredentialResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorGatewayResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorGatewayResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorMcpResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorMcpResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateConnectorMcpResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseToggleConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateConnectorResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorVisibilityResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType?), TypeInfoPropertyName = "NullableGetConnectorVisibilityResponseDataVisibilityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseSetConnectorVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseBatchToggleConnectorsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetConnectorOauthRedirectUrlResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource?), TypeInfoPropertyName = "NullableGetConnectorOauthRedirectUrlResponseDataSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertCategoriesResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListExpertCategoriesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateExpertCategoryResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseCreateExpertCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertCategoryResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseDeleteExpertCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListExpertsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource?), TypeInfoPropertyName = "NullableListExpertsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus?), TypeInfoPropertyName = "NullableListExpertsResponseDataItemPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType?), TypeInfoPropertyName = "NullableListExpertsResponseDataItemVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUploadExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus?), TypeInfoPropertyName = "NullableGetExpertResponseDataPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus?), TypeInfoPropertyName = "NullableGetExpertResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseDeleteExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateExpertResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertVisibilityResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetExpertVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType?), TypeInfoPropertyName = "NullableGetExpertVisibilityResponseDataType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListGroupsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetGroupResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetGroupResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseAddGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RemoveGroupMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseRemoveGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ReplaceGroupMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseReplaceGroupMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGrantLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryLicenseMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RevokeLicenseMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseRevokeLicenseMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode?), TypeInfoPropertyName = "NullableRevokeLicenseMembersResponseDataFailedListItemCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetLicenseOverviewResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetLicenseOverviewResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListOpenApiMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListOpenApiMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseAddOpenApiMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode?), TypeInfoPropertyName = "NullableAddOpenApiMembersResponseDataFailedListItemCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListModelsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource?), TypeInfoPropertyName = "NullableListModelsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope?), TypeInfoPropertyName = "NullableListModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetModelResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponseDataSource?), TypeInfoPropertyName = "NullableGetModelResponseDataSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetModelResponseDataScope?), TypeInfoPropertyName = "NullableGetModelResponseDataScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListAvailableModelsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListAvailableModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType?), TypeInfoPropertyName = "NullableListAvailableModelsResponseDataItemModelType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListBuiltinModelsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListBuiltinModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope?), TypeInfoPropertyName = "NullableListBuiltinModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListCustomModelsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListCustomModelsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope?), TypeInfoPropertyName = "NullableListCustomModelsResponseDataItemScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseCreateCustomModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetCustomModelResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetCustomModelResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope?), TypeInfoPropertyName = "NullableGetCustomModelResponseDataScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilityMetricRecordsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilityMetricSummaryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilityMetricTrendResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilitySessionsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilityTraceStatsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetObservabilityTraceDetailResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus?), TypeInfoPropertyName = "NullableGetObservabilityTraceDetailResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind?), TypeInfoPropertyName = "NullableGetObservabilityTraceDetailResponseDataSpanKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus?), TypeInfoPropertyName = "NullableGetObservabilityTraceDetailResponseDataSpanStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind?), TypeInfoPropertyName = "NullableGetObservabilityTraceDetailResponseDataSpanPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryObservabilityTracesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus?), TypeInfoPropertyName = "NullableQueryObservabilityTracesResponseDataRecordStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetResourcesOverviewResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType?), TypeInfoPropertyName = "NullableGetResourcesOverviewResponseDataItemResourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType?), TypeInfoPropertyName = "NullableGetResourcesOverviewResponseDataItemSourceSourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetSessionLogResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQuerySessionLogsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogSettingsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetSessionLogSettingsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillCategoriesResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListSkillCategoriesResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateSkillCategoryResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseCreateSkillCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillCategoryResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseDeleteSkillCategoryResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseListSkillsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource?), TypeInfoPropertyName = "NullableListSkillsResponseDataItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus?), TypeInfoPropertyName = "NullableListSkillsResponseDataItemPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType?), TypeInfoPropertyName = "NullableListSkillsResponseDataItemVisibilitySummaryType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUploadSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus?), TypeInfoPropertyName = "NullableGetSkillResponseDataPublishStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus?), TypeInfoPropertyName = "NullableGetSkillResponseDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseDeleteSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateSkillResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateSkillResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillVisibilityResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetSkillVisibilityResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType?), TypeInfoPropertyName = "NullableGetSkillVisibilityResponseDataType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetUsageDefaultQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode?), TypeInfoPropertyName = "NullableGetUsageDefaultQuotaResponseDataCycleMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateUsageDepartmentQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryUsageMemberDetailResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType?), TypeInfoPropertyName = "NullableQueryUsageMemberDetailResponseDataItemPrincipalType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(float?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryUsageMemberLimitsResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMembersResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseQueryUsageMembersResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus?), TypeInfoPropertyName = "NullableQueryUsageMembersResponseDataItemAuthStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseUpdateUsageMemberQuotaResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2>?), TypeInfoPropertyName = "NullableAllOfCommonResponseGetUsageQuotaCycleResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode?), TypeInfoPropertyName = "NullableGetUsageQuotaCycleResponseDataCycleMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ClientFilterDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ConnectorPolicyItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ConnectorPolicyScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ConnectorVisibilityScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DashboardResponseSummaryMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DashboardResponseChartsChart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DashboardResponseTrendsSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DashboardResponseTrendsSeriePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.BatchToggleConnectorsRequestItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.SetExpertVisibilityRequestScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.AddOpenApiMembersRequestMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.SetSkillVisibilityRequestScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSeriePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::System.Collections.Generic.List<byte[]>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<byte[]>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ConnectorPolicySummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListConnectorsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.BatchToggleConnectorsResponseDataFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListExpertCategoriesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListExpertsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DeleteExpertResponseDataOrphanPolicie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetExpertVisibilityResponseDataScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListGroupsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListGroupMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ReplaceGroupMembersResponseDataFailedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryLicenseMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataSuccessListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListOpenApiMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataSuccessListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListAvailableModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListCustomModelsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecordField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLine>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLinePoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilitySessionsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpan>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemUpcomingSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QuerySessionLogsResponseDataRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListSkillCategoriesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListSkillsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.DeleteSkillResponseDataOrphanPolicie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.GetSkillVisibilityResponseDataScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.QueryUsageMembersResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUser>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUserRole>))]
    internal sealed partial class SourceGenerationContextChunk1 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SourceGenerationContext Default { get; } = new(DefaultOptions);

        private SourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardCompletionResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardGenerationResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardMemberDataResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseInfoResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseLicenseResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1Response2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorPoliciesResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorPolicyResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorCredentialResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorGatewayResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorMcpResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorVisibilityResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertCategoriesResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateExpertCategoryResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertCategoryResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListExpertsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteExpertResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetExpertVisibilityResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetGroupResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListGroupMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RemoveGroupMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ReplaceGroupMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryLicenseMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.RevokeLicenseMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetLicenseOverviewResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListOpenApiMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListModelsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetModelResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListAvailableModelsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListBuiltinModelsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListCustomModelsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetCustomModelResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogSettingsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillCategoriesResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateSkillCategoryResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillCategoryResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateSkillResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSkillVisibilityResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMembersResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.AllOfJsonConverter<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2>());
            options.Converters.Add(new global::WorkBuddy.Admin.JsonConverters.UnixTimestampJsonConverter());

            options.Converters.Add(new LazyEnumJsonConverterFactory());

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.MemberFilterType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.MemberFilterType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.PluginFilterType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.PluginFilterType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ToggleExpertSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ToggleExpertSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ToggleSkillSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ToggleSkillSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus?)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode)

                    || typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ClientFilterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ClientFilterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ClientFilterDataItemVersionsTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ClientFilterDataItemVersionsType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ClientFilterDataItemVersionsTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorMCPInputTransportJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorMCPInputTransport?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorMCPInputTransportNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorPolicyScopeScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorPolicyScopeScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorPolicySummaryPolicyTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorPolicySummaryPolicyTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilityScopeScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilityScopeScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilitySummaryTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ConnectorVisibilitySummaryType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilitySummaryTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.DashboardResponseSummaryMetricChangeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseSummaryMetricChangeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.DashboardResponseSummaryMetricChangeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.DashboardResponseChartsChartTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.DashboardResponseChartsChartType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.DashboardResponseChartsChartTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.MemberFilterType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.MemberFilterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.MemberFilterType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.MemberFilterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.PluginFilterType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.PluginFilterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.PluginFilterType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.PluginFilterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityRequestViewTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityRequestViewTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestViewTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestViewTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestCompletionOptionsLanguageFilterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestCompletionOptionsModelsTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModelsType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardCompletionRequestCompletionOptionsModelsTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestViewTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestViewTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestDialogOptionsAbilitiesTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestDialogOptionsAbilitiesTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestDialogOptionsModelsTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModelsType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestDialogOptionsModelsTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardGenerationRequestViewTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardGenerationRequestViewTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardGenerationRequestGenerationOptionsLanguageFilterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardMemberDataRequestMemberOptionsSortOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardMemberDataRequestMemberOptionsSortOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateConnectorPolicyRequestPolicyTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateConnectorPolicyRequestPolicyTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateConnectorPolicyRequestPolicyTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateConnectorPolicyRequestPolicyTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateConnectorRequestAuthTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateConnectorRequestAuthType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateConnectorRequestAuthTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetConnectorVisibilityRequestVisibilityTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetConnectorVisibilityRequestVisibilityTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.BatchToggleConnectorsRequestItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.BatchToggleConnectorsRequestItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UploadExpertRequestPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UploadExpertRequestPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UploadExpertRequestPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateExpertRequestPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateExpertRequestPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateExpertRequestStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateExpertRequestStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateExpertRequestStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestScopeScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestScopeScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetModelVisibilityRequestScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetModelVisibilityRequestScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetModelVisibilityRequestScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetBuiltinModelVisibilityRequestScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetBuiltinModelVisibilityRequestScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateCustomModelRequestScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.CreateCustomModelRequestScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.CreateCustomModelRequestScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetCustomModelVisibilityRequestScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetCustomModelVisibilityRequestScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetCustomModelVisibilityRequestScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestOrderByOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestOrderByOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGranularityJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGranularityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterKeyJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterKeyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterOpJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterOpNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UploadSkillRequestPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UploadSkillRequestPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UploadSkillRequestPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateSkillRequestStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilityRequestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilityRequestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilityRequestScopeScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilityRequestScopeScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageDefaultQuotaRequestLimitTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageDefaultQuotaRequestLimitTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageDepartmentQuotaRequestLimitTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageDepartmentQuotaRequestLimitTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMemberDetailRequestPrincipalTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMemberDetailRequestPrincipalTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersRequestAuthStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersRequestAuthStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageMemberQuotaRequestLimitTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.UpdateUsageMemberQuotaRequestLimitTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorPoliciesPolicyTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorPoliciesPolicyTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ToggleExpertSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ToggleExpertSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ToggleExpertSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ToggleExpertSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilitySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetExpertVisibilitySource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilitySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertVisibilitySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilitySource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertVisibilitySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ToggleSkillSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ToggleSkillSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ToggleSkillSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ToggleSkillSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilitySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.SetSkillVisibilitySource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilitySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillVisibilitySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilitySource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillVisibilitySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataSummaryMetricChangeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataSummaryMetricChangeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataChartsChartTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataChartsChartTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetConnectorVisibilityResponseDataVisibilityTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorVisibilityResponseDataVisibilityType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetConnectorVisibilityResponseDataVisibilityTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetConnectorOauthRedirectUrlResponseDataSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetConnectorOauthRedirectUrlResponseDataSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemVisibilitySummaryTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemVisibilitySummaryTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertResponseDataStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertVisibilityResponseDataTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetExpertVisibilityResponseDataTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.RevokeLicenseMembersResponseDataFailedListItemCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.RevokeLicenseMembersResponseDataFailedListItemCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.AddOpenApiMembersResponseDataFailedListItemCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.AddOpenApiMembersResponseDataFailedListItemCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListModelsResponseDataItemScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetModelResponseDataScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListAvailableModelsResponseDataItemModelTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListAvailableModelsResponseDataItemModelTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListBuiltinModelsResponseDataItemScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListBuiltinModelsResponseDataItemScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListCustomModelsResponseDataItemScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListCustomModelsResponseDataItemScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetCustomModelResponseDataScopeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetCustomModelResponseDataScope?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetCustomModelResponseDataScopeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanKindJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanPayloadKindJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanPayloadKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityTracesResponseDataRecordStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryObservabilityTracesResponseDataRecordStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemResourceTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemResourceTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemSourceSourceTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemSourceSourceTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemVisibilitySummaryTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummaryType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemVisibilitySummaryTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataPublishStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataPublishStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillResponseDataStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillVisibilityResponseDataTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetSkillVisibilityResponseDataTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetUsageDefaultQuotaResponseDataCycleModeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseDataCycleMode?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetUsageDefaultQuotaResponseDataCycleModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMemberDetailResponseDataItemPrincipalTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMemberDetailResponseDataItemPrincipalTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersResponseDataItemAuthStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersResponseDataItemAuthStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetUsageQuotaCycleResponseDataCycleModeJsonConverter();
                }

                if (typeToConvert == typeof(global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode?))
                {
                    return new global::WorkBuddy.Admin.JsonConverters.GetUsageQuotaCycleResponseDataCycleModeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[2];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),

                    1 => new SourceGenerationContextChunk1(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}