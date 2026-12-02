
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete
#pragma warning disable CS3016 // Arrays as attribute arguments is not CLS-compliant

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Qoder.Admin.JsonConverters.AiCodeRangeAnnotationGroupTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.AiCodeRangeAnnotationGroupTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.AiCodeSourceJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.AiCodeSourceNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.BillingGroupResolveFailureReasonJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.BillingGroupResolveFailureReasonNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.CreateExtensionCollectionRequestTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.CreateExtensionCollectionRequestTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.EmailInvitationRoleJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.EmailInvitationRoleNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.EmailInvitationStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.EmailInvitationStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestSourceTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestSourceTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestOnConflictJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestOnConflictNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.JoinRequestStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.JoinRequestStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketChangelogOperatorTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketChangelogOperatorTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerProtocolJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerProtocolNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerRuntimeKindJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerRuntimeKindNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketDistributionScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketDistributionScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketDistributionClientPolicyJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketDistributionClientPolicyNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketExtensionTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketExtensionTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketExtensionCollectionTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketExtensionCollectionTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateSourceTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateSourceTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketVisibilityScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MarketVisibilityScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberQuotaStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberQuotaStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberRoleJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberRoleNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.MemberStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ModelScenarioTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ModelScenarioTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ModelVisibilityScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ModelVisibilityScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.PublicMetaEgressIpIpVersionJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.PublicMetaEgressIpIpVersionNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountKeyStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountKeyStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountUsageEventPrincipalTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountUsageEventPrincipalTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestClientPolicyJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestClientPolicyNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageApplicabilityConditionMatchTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageApplicabilityConditionMatchTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageSourceJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageSourceNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageSeatMonthBatchStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageSeatMonthBatchStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageServiceAccountResourcePackageStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UsageServiceAccountResourcePackageStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsProductJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsProductNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsVisibilityScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionCollectionsVisibilityScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsScopeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsScopeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsContainJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListExtensionsContainNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.GetMemberUsageSummaryGroupByJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.GetMemberUsageSummaryGroupByNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListOfficialModelsScenarioTypeJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListOfficialModelsScenarioTypeNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesOrderByJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesOrderByNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesOrderJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListResourcePackagesOrderNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListSeatMonthBatchesStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListSeatMonthBatchesStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountsStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountsStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountKeysStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountKeysStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountResourcePackagesStatusJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ListServiceAccountResourcePackagesStatusNullableJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.ServiceAccountKeyWithTokenJsonConverter),

            typeof(global::Qoder.Admin.JsonConverters.UnixTimestampJsonConverter),
        })]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AddGroupMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AddGroupMembersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.GroupMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GroupMember))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeCommitDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeRangeAnnotation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeCommitDetailList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeCommitDetail>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeDailyTrendExtItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeDailyTrendItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeDailyTrendNextItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeFileExtensionStat))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeLineRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeMemberRankingItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotationGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeRangeAnnotationGroup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeSource), TypeInfoPropertyName = "AiCodeSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeRangeAnnotationGroupType), TypeInfoPropertyName = "AiCodeRangeAnnotationGroupType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeLineRange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeRepo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeStatsOverview))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingChange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChangeFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingChangeFile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingChangeList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingPagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingCommit))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AiCodeTrackingCommitList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingCommit>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ApproveJoinRequestRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberRole), TypeInfoPropertyName = "MemberRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ApproveJoinRequestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.JoinRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.AssignBillingGroupMemberRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchCreateEmailInvitationsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.EmailInvitationRole), TypeInfoPropertyName = "EmailInvitationRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchCreateEmailInvitationsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.EmailInvitation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitationFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.EmailInvitationFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchGetMemberQuotaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchGetMemberQuotaResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BatchMemberQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchMemberQuota))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberQuotaInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberQuotaStatus), TypeInfoPropertyName = "MemberQuotaStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchUpdateExtensionCategoriesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketCategoryBatchUpdateItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketCategoryBatchUpdateItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchUpdateExtensionCategoriesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCategory>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionCategory))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchUpdateMemberAddOnCapRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BatchUpdateMemberAddOnCapResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MemberAddOnCapUpdateResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberAddOnCapUpdateResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroupMember))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroupPeriod))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroupResolveFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroupResolveFailureReason), TypeInfoPropertyName = "BillingGroupResolveFailureReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.BillingGroupUsageRow))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CancelEmailInvitationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateBillingGroupRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateConnectorInCollectionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketConnectorConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketDistribution))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateExtensionCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateExtensionCollectionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateExtensionCollectionRequestType), TypeInfoPropertyName = "CreateExtensionCollectionRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketVisibility))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateExtensionInCollectionMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateExtensionInCollectionMultipartRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateGroupRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateInvitationCodeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateInvitationCodeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.InvitationCode))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateMemberRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateMemberResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.Member))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateServiceAccountKeyRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateServiceAccountRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateServiceAccountTokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.CreateServiceAccountTokenResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.DeleteEmailInvitationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.DeleteMemberResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.EmailInvitationStatus), TypeInfoPropertyName = "EmailInvitationStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.EmptyObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetAiCodeMemberRankingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeMemberRankingItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendExtItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendNextItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetAiCodeTrackingCommitDetailsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetAiCodeTrackingCommitDetailsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetBillingGroupUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupUsageRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetMemberUsageSummaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetServiceAccountUsageSummaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.Group))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GroupMemberUsageLimit))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ImportMarketplaceItemRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ImportMarketplaceItemRequestSourceType), TypeInfoPropertyName = "ImportMarketplaceItemRequestSourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ImportMarketplaceItemRequestOnConflict), TypeInfoPropertyName = "ImportMarketplaceItemRequestOnConflict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.InvitationLinkSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.JoinRequestInvitee))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.JoinRequestStatus), TypeInfoPropertyName = "JoinRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListAiCodeFileExtensionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeFileExtensionStat>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListAiCodeReposResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRepo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListAiCodeTrackingChangesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListAiCodeTrackingCommitsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListBillingGroupMembersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListBillingGroupsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListBillingGroupUsagePeriodsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupPeriod>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListEmailInvitationsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionCategoriesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionChangelogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionChangelog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionChangelog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionCollectionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCollection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionCollection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListGroupMembersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListGroupsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.Group>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListInvitationCodesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.InvitationCode>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListJoinRequestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.JoinRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListMarketplaceItemsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketplaceCandidate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketplaceCandidate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListMembersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.Member>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListMemberUsageEventsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListOfficialModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ModelScenario>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelScenario))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListOrganizationUsageEventsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListResourcePackagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageResourcePackage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageResourcePackage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListSeatMonthBatchesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageSeatMonthBatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageSeatMonthBatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListSeatMonthUsagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageSeatMonthUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageSeatMonthUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountKeysResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountKey>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountKey))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountResourcePackagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageServiceAccountResourcePackage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageServiceAccountResourcePackage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountPeriod))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountUsageEventsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountUsageEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountUsagePeriodsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageBillingPeriod>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountUsageBillingPeriod))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketChangelogOperator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketChangelogOperatorType), TypeInfoPropertyName = "MarketChangelogOperatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.MarketConnectorServer>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketConnectorServer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketConnectorServerProtocol), TypeInfoPropertyName = "MarketConnectorServerProtocol2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketConnectorServerRuntimeKind), TypeInfoPropertyName = "MarketConnectorServerRuntimeKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketDistributionScope), TypeInfoPropertyName = "MarketDistributionScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketDistributionClientPolicy), TypeInfoPropertyName = "MarketDistributionClientPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionType), TypeInfoPropertyName = "MarketExtensionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionCategoryEnvelope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionCollectionType), TypeInfoPropertyName = "MarketExtensionCollectionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionCollectionEnvelope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionDownload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketExtensionEnvelope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketImportResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketplaceCandidateSourceType), TypeInfoPropertyName = "MarketplaceCandidateSourceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketplaceCandidateStatus), TypeInfoPropertyName = "MarketplaceCandidateStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MarketVisibilityScope), TypeInfoPropertyName = "MarketVisibilityScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberStatus), TypeInfoPropertyName = "MemberStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberAddOnCap))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberQuota))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberQuotaSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.MemberStatistics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelNewModelDefaultVisibility))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelPolicy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelVisibilityScope), TypeInfoPropertyName = "ModelVisibilityScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelPolicyUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelScenarioType), TypeInfoPropertyName = "ModelScenarioType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ModelScenarioTypeError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.PublicMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaEgressIp>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.PublicMetaEgressIp))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomain>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.PublicMetaDomain))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomainDetail>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.PublicMetaDomainDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.PublicMetaEgressIpIpVersion), TypeInfoPropertyName = "PublicMetaEgressIpIpVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.RejectJoinRequestRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.RejectJoinRequestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.RemoveGroupMembersRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ResendEmailInvitationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ResetMemberPasswordRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ResetMemberPasswordResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ResolveBillingGroupsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ResolveBillingGroupsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupResolveFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountStatus), TypeInfoPropertyName = "ServiceAccountStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountKeyStatus), TypeInfoPropertyName = "ServiceAccountKeyStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountKeyWithToken), TypeInfoPropertyName = "ServiceAccountKeyWithToken2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ServiceAccountUsageEventPrincipalType), TypeInfoPropertyName = "ServiceAccountUsageEventPrincipalType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.SetBillingGroupLimitRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateBillingGroupRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionCategoryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionCollectionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionDistributionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionDistributionRequestScope), TypeInfoPropertyName = "UpdateExtensionDistributionRequestScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionDistributionRequestClientPolicy), TypeInfoPropertyName = "UpdateExtensionDistributionRequestClientPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionMetadataRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionPackageMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateExtensionPackageMultipartRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateGroupRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateInvitationLinkSettingsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateMemberAddOnCapRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateMemberProfileRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateMemberProfileResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateMemberRoleRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateNewModelDefaultVisibilityRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateOfficialModelPoliciesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateOfficialModelPoliciesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UpdateServiceAccountRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageApplicabilityCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageApplicabilityConditionMatchType), TypeInfoPropertyName = "UsageApplicabilityConditionMatchType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageResourcePackageSource), TypeInfoPropertyName = "UsageResourcePackageSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageResourcePackageStatus), TypeInfoPropertyName = "UsageResourcePackageStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageSeatMonthBatchStatus), TypeInfoPropertyName = "UsageSeatMonthBatchStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.UsageServiceAccountResourcePackageStatus), TypeInfoPropertyName = "UsageServiceAccountResourcePackageStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.UsageApplicabilityCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionCollectionsType), TypeInfoPropertyName = "ListExtensionCollectionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionCollectionsProduct), TypeInfoPropertyName = "ListExtensionCollectionsProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionCollectionsVisibilityScope), TypeInfoPropertyName = "ListExtensionCollectionsVisibilityScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionsType), TypeInfoPropertyName = "ListExtensionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionsStatus), TypeInfoPropertyName = "ListExtensionsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionsScope), TypeInfoPropertyName = "ListExtensionsScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Qoder.Admin.ListExtensionsContain>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListExtensionsContain), TypeInfoPropertyName = "ListExtensionsContain2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.GetMemberUsageSummaryGroupBy), TypeInfoPropertyName = "GetMemberUsageSummaryGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListOfficialModelsScenarioType), TypeInfoPropertyName = "ListOfficialModelsScenarioType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListResourcePackagesStatus), TypeInfoPropertyName = "ListResourcePackagesStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListResourcePackagesOrderBy), TypeInfoPropertyName = "ListResourcePackagesOrderBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListResourcePackagesOrder), TypeInfoPropertyName = "ListResourcePackagesOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListSeatMonthBatchesStatus), TypeInfoPropertyName = "ListSeatMonthBatchesStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountsStatus), TypeInfoPropertyName = "ListServiceAccountsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountKeysStatus), TypeInfoPropertyName = "ListServiceAccountKeysStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Qoder.Admin.ListServiceAccountResourcePackagesStatus), TypeInfoPropertyName = "ListServiceAccountResourcePackagesStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.GroupMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeRangeAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeCommitDetail>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeRangeAnnotationGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeLineRange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeTrackingChangeFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeTrackingChange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeTrackingCommit>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.EmailInvitation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.EmailInvitationFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BatchMemberQuota>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketCategoryBatchUpdateItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketExtensionCategory>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MemberAddOnCapUpdateResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeMemberRankingItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeDailyTrendItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeDailyTrendExtItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeDailyTrendNextItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BillingGroupUsageRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeFileExtensionStat>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.AiCodeRepo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BillingGroupMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BillingGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BillingGroupPeriod>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketExtensionChangelog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketExtensionCollection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketExtension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.Group>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.InvitationCode>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.JoinRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketplaceCandidate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.Member>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ModelScenario>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageResourcePackage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageSeatMonthBatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageSeatMonthUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ServiceAccountKey>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageServiceAccountResourcePackage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ServiceAccount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ServiceAccountUsageEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ServiceAccountUsageBillingPeriod>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.MarketConnectorServer>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ModelPolicy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.PublicMetaEgressIp>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.PublicMetaDomain>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.PublicMetaDomainDetail>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.BillingGroupResolveFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ModelPolicyUpdate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.UsageApplicabilityCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Qoder.Admin.ListExtensionsContain>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}