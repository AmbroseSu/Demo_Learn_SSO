using Duende.IdentityServer.Models;

namespace IdentityServer
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
            new IdentityResource[]
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResource("userInfo", "Extra UserInfo", ["role"]),
            };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("scope1"),
                new ApiScope("scope2")
                {
                    UserClaims = {"name", "role"}
                },
            };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                // m2m client credentials flow client
                new Client
                {
                    ClientId = "m2m.client",
                    ClientName = "Client Credentials Client",

                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("511536EF-F270-4058-80CA-1C89C192F69A".Sha256()) },

                    AllowedScopes = { "scope1" }
                },

                // interactive client using code flow + pkce
                new Client
                {
                    ClientId = "blazor1",
                    ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,

                    RedirectUris = { "https://localhost:6001/signin-oidc" },
                    FrontChannelLogoutUri = "https://localhost:6001/signout-oidc",
                    PostLogoutRedirectUris = { "https://localhost:6001/signout-callback-oidc" },

                    AllowOfflineAccess = true,
                    AllowedScopes = { "openid", "profile", "scope2", "userInfo" },
                    AlwaysIncludeUserClaimsInIdToken = true,
                },
                new Client
                {
                    ClientId = "blazor2",
                    ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,

                    RedirectUris = { "https://localhost:6002/signin-oidc" },
                    FrontChannelLogoutUri = "https://localhost:6002/signout-oidc",
                    PostLogoutRedirectUris = { "https://localhost:6002/signout-callback-oidc" },

                    AllowOfflineAccess = true,
                    AllowedScopes = { "openid", "profile", "scope2", "userInfo" },
                    AlwaysIncludeUserClaimsInIdToken = true,
                },
                new Client
                {
                    ClientId = "react1",
                    ClientName = "React App 1",
                    AllowedGrantTypes = GrantTypes.Code,
                    RequireClientSecret = false,

                    RedirectUris = { "http://localhost:5173/callback" },
                    PostLogoutRedirectUris = { "http://localhost:5173/" },
                    AllowedCorsOrigins = { "http://localhost:5173" },

                    AllowedScopes = { "openid", "profile", "scope2", "userInfo" },
                    AllowAccessTokensViaBrowser = true
                },

                new Client
                {
                    ClientId = "react2",
                    ClientName = "React App 2",
                    AllowedGrantTypes = GrantTypes.Code,
                    RequireClientSecret = false,

                    RedirectUris = { "http://localhost:5174/callback" },
                    PostLogoutRedirectUris = { "http://localhost:5174/" },
                    AllowedCorsOrigins = { "http://localhost:5174" },

                    AllowedScopes = { "openid", "profile", "scope2", "userInfo" },
                    AllowAccessTokensViaBrowser = true
                },
            };
    }
}
