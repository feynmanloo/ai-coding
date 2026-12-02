#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 创建或轮转长期 Key 的响应：Key 对象加一次性明文 `token`。
    /// </summary>
    public readonly partial struct ServiceAccountKeyWithToken : global::System.IEquatable<ServiceAccountKeyWithToken>
    {
        /// <summary>
        /// 长期 Service Account Key（不含明文 token）。`status=active` 仅表示未被吊销；若 `isExpired=true`，该 Key 同样不能用于认证。
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qoder.Admin.ServiceAccountKey? ServiceAccountKey { get; init; }
#else
        public global::Qoder.Admin.ServiceAccountKey? ServiceAccountKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceAccountKey))]
#endif
        public bool IsServiceAccountKey => ServiceAccountKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceAccountKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qoder.Admin.ServiceAccountKey? value)
        {
            value = ServiceAccountKey;
            return IsServiceAccountKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qoder.Admin.ServiceAccountKey PickServiceAccountKey() => IsServiceAccountKey
            ? ServiceAccountKey!
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceAccountKey' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? ServiceAccountKeyWithTokenVariant2 { get; init; }
#else
        public global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? ServiceAccountKeyWithTokenVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceAccountKeyWithTokenVariant2))]
#endif
        public bool IsServiceAccountKeyWithTokenVariant2 => ServiceAccountKeyWithTokenVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceAccountKeyWithTokenVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? value)
        {
            value = ServiceAccountKeyWithTokenVariant2;
            return IsServiceAccountKeyWithTokenVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2 PickServiceAccountKeyWithTokenVariant2() => IsServiceAccountKeyWithTokenVariant2
            ? ServiceAccountKeyWithTokenVariant2!
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceAccountKeyWithTokenVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ServiceAccountKeyWithToken(global::Qoder.Admin.ServiceAccountKey value) => new ServiceAccountKeyWithToken((global::Qoder.Admin.ServiceAccountKey?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qoder.Admin.ServiceAccountKey?(ServiceAccountKeyWithToken @this) => @this.ServiceAccountKey;

        /// <summary>
        ///
        /// </summary>
        public ServiceAccountKeyWithToken(global::Qoder.Admin.ServiceAccountKey? value)
        {
            ServiceAccountKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ServiceAccountKeyWithToken FromServiceAccountKey(global::Qoder.Admin.ServiceAccountKey? value) => new ServiceAccountKeyWithToken(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ServiceAccountKeyWithToken(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2 value) => new ServiceAccountKeyWithToken((global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2?(ServiceAccountKeyWithToken @this) => @this.ServiceAccountKeyWithTokenVariant2;

        /// <summary>
        ///
        /// </summary>
        public ServiceAccountKeyWithToken(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? value)
        {
            ServiceAccountKeyWithTokenVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ServiceAccountKeyWithToken FromServiceAccountKeyWithTokenVariant2(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? value) => new ServiceAccountKeyWithToken(value);

        /// <summary>
        ///
        /// </summary>
        public ServiceAccountKeyWithToken(
            global::Qoder.Admin.ServiceAccountKey? serviceAccountKey,
            global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? serviceAccountKeyWithTokenVariant2
            )
        {
            ServiceAccountKey = serviceAccountKey;
            ServiceAccountKeyWithTokenVariant2 = serviceAccountKeyWithTokenVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ServiceAccountKeyWithTokenVariant2 as object ??
            ServiceAccountKey as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ServiceAccountKey?.ToString() ??
            ServiceAccountKeyWithTokenVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsServiceAccountKey && IsServiceAccountKeyWithTokenVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Qoder.Admin.ServiceAccountKey, TResult>? serviceAccountKey = null,
            global::System.Func<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2, TResult>? serviceAccountKeyWithTokenVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IsServiceAccountKey && serviceAccountKey != null)
            {
                return serviceAccountKey(ServiceAccountKey!);
            }
            else if (IsServiceAccountKeyWithTokenVariant2 && serviceAccountKeyWithTokenVariant2 != null)
            {
                return serviceAccountKeyWithTokenVariant2(ServiceAccountKeyWithTokenVariant2!);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Qoder.Admin.ServiceAccountKey>? serviceAccountKey = null,

            global::System.Action<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2>? serviceAccountKeyWithTokenVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IsServiceAccountKey)
            {
                serviceAccountKey?.Invoke(ServiceAccountKey!);
            }
            else if (IsServiceAccountKeyWithTokenVariant2)
            {
                serviceAccountKeyWithTokenVariant2?.Invoke(ServiceAccountKeyWithTokenVariant2!);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Qoder.Admin.ServiceAccountKey>? serviceAccountKey = null,
            global::System.Action<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2>? serviceAccountKeyWithTokenVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IsServiceAccountKey)
            {
                serviceAccountKey?.Invoke(ServiceAccountKey!);
            }
            else if (IsServiceAccountKeyWithTokenVariant2)
            {
                serviceAccountKeyWithTokenVariant2?.Invoke(ServiceAccountKeyWithTokenVariant2!);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ServiceAccountKey,
                typeof(global::Qoder.Admin.ServiceAccountKey),
                ServiceAccountKeyWithTokenVariant2,
                typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ServiceAccountKeyWithToken other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Qoder.Admin.ServiceAccountKey?>.Default.Equals(ServiceAccountKey, other.ServiceAccountKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2?>.Default.Equals(ServiceAccountKeyWithTokenVariant2, other.ServiceAccountKeyWithTokenVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ServiceAccountKeyWithToken obj1, ServiceAccountKeyWithToken obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ServiceAccountKeyWithToken>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ServiceAccountKeyWithToken obj1, ServiceAccountKeyWithToken obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ServiceAccountKeyWithToken o && Equals(o);
        }
    }
}
