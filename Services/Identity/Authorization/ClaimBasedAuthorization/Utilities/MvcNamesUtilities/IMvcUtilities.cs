using System.Collections.Immutable;

namespace Services
{
    public interface IMvcUtilities
    {
        public ImmutableHashSet<MvcNamesModel> MvcInfo { get; }

        public ImmutableHashSet<MvcNamesModel> MvcInfoForActionsThatRequireClaimBasedAuthorization { get; }
    }
}
