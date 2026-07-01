using Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace GVEX.API
{
    public static class IdentityControllerClaimValues
    {

        public const string User = nameof(User);
        public const string UserPersian = "User";


        public const string Admin = nameof(Admin);
        public const string AdminPersian = "Admin";

        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;

        static IdentityControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(IdentityControllerClaimValues))//اینجا مشخص میشه که فقط عناصر همین کلاس را بررسی میکنیم و در لیست اضافه می کنیم
                    .ToList()
                    .AsReadOnly();
        }
    }
}
