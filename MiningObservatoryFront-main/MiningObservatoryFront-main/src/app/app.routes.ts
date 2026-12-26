import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { StudiesAndResearchDetailComponent } from './features/studies-and-research/studies-and-research-detail/studies-and-research-detail.component';
import { LoginComponent } from './features/auth/login/login.component';
import { PortalComponent } from './features/portal/portal.component';
import { LicensedMiningEstablishmentsComponent } from './features/portal/facility-management/licensed-mining-establishments/licensed-mining-establishments.component';
import { getStudyDetailsResolver } from './Resolver/get-study-details.resolver';
import { PageNotFoundComponent } from './shared/page-not-found/page-not-found.component';
import { CompanyProfileManagementComponent } from './features/company-profile-management/company-profile-management.component';
import { SignUpComponent } from './features/auth/sign-up/sign-up.component';
import { AllCompanyProfileComponent } from './features/all-company-profile/all-company-profile.component';
import { AccountManagementComponent } from './features/auth/account-management/account-management.component';
import { RawMaterialsComponent } from './features/portal/raw-materials/raw-materials.component';
import { hasRoleGuard } from './Guards/has-role.guard';
import { InvestmentOpportunitiyDetailsComponent } from './features/portal/investment-opportunities/investment-opportunitiy-details/investment-opportunitiy-details.component';
import { investmentOpportunityByIdResolver } from './Resolver/investment-opportunity-by-id.resolver';
import { facilitiesResolver } from './Resolver/facilities.resolver';
import { materialDataResolver } from './Resolver/material-data.resolver';
import { AccountCompanyManagemenComponent } from './features/portal/company-management/account-company-managemen/account-company-managemen.component';
import { companyProfileResolver } from './Resolver/company-profile.resolver';
import { newDetailResolver } from './Resolver/new-detail.resolver';
import { allstudiesResearchResolver } from './Resolver/allstudies-research.resolver';
import { allNewsResolver } from './Resolver/all-news.resolver';
import { materialsDetailsResolver } from './Resolver/materials-details.resolver';
import { bussnessSectorResolver } from './Resolver/bussness-sector-.resolver';
import { StaffProfileComponent } from './features/auth/staff-profile/staff-profile.component';
import { routeTitelResolver } from './Resolver/route-titel.resolver';
import { StudiesDetailsComponent } from './features/portal/studie-and-research-managemnet/studies-details/studies-details.component';
import { ForgotPasswordComponent } from './features/auth/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './features/auth/reset-password/reset-password.component';
import { ConfirmEmailComponent } from './features/auth/confirm-email/confirmemail.component';



export const routes: Routes = [
    {
        path: 'staff-profile',
        data: { pageName: 'staff-profile' },
        component: StaffProfileComponent,
    },
    {
        path: 'facilities',
        title: routeTitelResolver as any,
        data: { pageName: 'facilities' },
        loadComponent: () =>
            import('./features/facilities/facilities.component').then(
                (m) => m.FacilitiesComponent // Name of the exported component
            ),
        resolve: {
            viewbag: facilitiesResolver
        }
    },
    {
        path: 'investment-opportunities-details/:id',
        title: routeTitelResolver as any,
        data: { pageName: 'investment-opportunities-details' },
        component: InvestmentOpportunitiyDetailsComponent,
        resolve: {
            viewbag: investmentOpportunityByIdResolver
        }
    },
    {
        path: 'new-detail/:id',
        data: { pageName: 'new-detail' },
        title: routeTitelResolver as any,
        loadComponent: () =>
            import('./features/all-news/new-detail/new-detail.component').then(
                (m) => m.NewDetailComponent // Name of the exported component
            ),
        resolve: {
            viewBag: newDetailResolver
        }
    },
    {
        path: 'minerals-data',
        title: routeTitelResolver as any,
        data: { pageName: 'minerals-data' },
        loadComponent: () =>
            import('./features/material-data/material-data.component').then(
                (m) => m.MaterialDataComponent // Name of the exported component
            ),
        resolve: {
            viewbag: materialDataResolver
        }
    }
    ,
    {
        path: 'all-materials',
        loadComponent: () =>
            import('./features/all-material-card/all-material-card.component').then(
                (m) => m.AllMaterialCardComponent // Name of the exported component
            ),
    },
    {
        path: 'materials-details/:id',
        loadComponent: () =>
            import('./features/material-data/material-details/material-details.component').then(
                (m) => m.MaterialDetailsComponent // Name of the exported component
            ),
        resolve: {
            viewData: materialsDetailsResolver
        }
    },
    {
        path: 'studies-research',
        title: routeTitelResolver as any,
        data: { pageName: 'studies-research' },
        loadComponent: () =>
            import('./features/studies-and-research/studies-and-research.component').then(
                (m) => m.StudiesAndResearchComponent // Name of the exported component
            ),
        resolve: {
            viewData: allstudiesResearchResolver
        }
    },
    {
        path: 'studies-research/:categoryId/details/:id',
        component: StudiesAndResearchDetailComponent,
        resolve: {
            studyDetails: getStudyDetailsResolver
        }
    },
    {
        path: 'business-sector',
        title: routeTitelResolver as any,
        data: { pageName: 'business-sector' },
        loadComponent: () =>
            import('./features/business-sector/business-sector.component').then(
                (m) => m.BusinessSectorComponent // Name of the exported component
            ),
        resolve: {
            viewData: bussnessSectorResolver
        }
    },
    {
        path: 'login',
        title: routeTitelResolver as any,
        data: { pageName: 'login' },
        component: LoginComponent
    },
    {
        path: 'forgot-password',
        title: routeTitelResolver as any,
        component: ForgotPasswordComponent,
        data: { pageName: 'Forgot Password' },
    },
    { path: 'reset-password', component: ResetPasswordComponent },
    {
        path: 'all-investment-opportunities',
        loadComponent: () =>
            import('./features/all-investment-opportuniti/all-investment-opportuniti.component').then(
                (m) => m.AllInvestmentOpportunitiComponent // Name of the exported component
            ),
    },
    {
        path: 'confirm-email',
        component: ConfirmEmailComponent,
        data: { pageName: 'confirm email' },
    },
    {
        path: 'company-profile/:companyAccountId',
        loadComponent: () =>
            import('./features/company-list/company-profile/company-profile.component').then(
                (m) => m.CompanyProfileComponent // Name of the exported component
            ),
        resolve: {
            viewData: companyProfileResolver
        }
    },
    {
        path: 'privacy',
        loadComponent: () =>
            import('./shared/privacy/privacy.component').then(
                (m) => m.PrivacyComponent // Name of the exported component
            ),
    },
    {
        path: 'sharing-data-policy',
        loadComponent: () =>
            import('./shared/data-sharing-policy/sharing-data-policy.component').then(
                (m) => m.SharingDataPolicyComponent // Name of the exported component
            ),
    },
    {
        path: 'open-data-policy',
        loadComponent: () =>
            import('./shared/open-data-policy/open-data-policy.component').then(
                (m) => m.OpenDataPolicyComponent // Name of the exported component
            ),
    },
    {
        path: "portal",
        component: PortalComponent,
        children: [
            {
                path: "dashboard",
                loadComponent: () =>
                    import('./features/portal/dashboard/dashboard.component').then(
                        (m) => m.DashboardComponent // Name of the exported component
                    ),
            },
            {
                path: 'maps-management-list',
                loadComponent: () =>
                    import('./features/portal/maps/list/mining-area-maps-list-management.component').then(
                        (m) => m.MiningAreaMapsListManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'maps-management',
                loadComponent: () =>
                    import('./features/portal/maps/mining-area-maps-management.component').then(
                        (m) => m.MiningAreaMapsManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'maps-management/:id',
                loadComponent: () =>
                    import('./features/portal/maps/mining-area-maps-management.component').then(
                        (m) => m.MiningAreaMapsManagementComponent // Name of the exported component
                    ),
            },

            {
                path: 'heroSection',
                loadComponent: () =>
                    import('./features/portal/dashboard/hero-secton-management/hero-secton-management.component').then(
                        (m) => m.HeroSectonManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'mining-sector-numbers',
                loadComponent: () =>
                    import('./features/portal/dashboard/mining-sector-numbers/mining-sector-numbers.component').then(
                        (m) => m.MiningSectorNumbersComponent // Name of the exported component
                    ),
            },
            {
                path: 'about-observatory',

                loadComponent: () =>
                    import('./features/portal/dashboard/about-the-observatory/about-the-observatory.component').then(
                        (m) => m.AboutTheObservatoryComponent // Name of the exported component
                    ),
            },
            {
                path: 'research-studies',
                loadComponent: () =>
                    import('./features/portal/dashboard/research-and-studies-management/research-and-studies-management.component').then(
                        (m) => m.ResearchAndStudiesManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'mining-installations-management',

                loadComponent: () =>
                    import('./features/portal/dashboard/mining-installations-management/mining-installations-management.component').then(
                        (m) => m.MiningInstallationsManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'logistics-management',
                loadComponent: () =>
                    import('./features/portal/dashboard/logistics-companies-management/logistics-companies-management.component').then(
                        (m) => m.LogisticsCompaniesManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'mining-area',
                loadComponent: () =>
                    import('./features/portal/dashboard/mining-area/mining-area.component').then(
                        (m) => m.MiningAreaComponent // Name of the exported component
                    ),
            },
            {
                path: 'mining-area-details',
                loadComponent: () =>
                    import('./features/portal/dashboard/mining-area/mining-area-details/mining-area-details.component').then(
                        (m) => m.MiningAreaDetailsComponent // Name of the exported component
                    ),
            },
            {
                path: 'facility-management',
                loadComponent: () =>
                    import('./features/portal/facility-management/facility-management.component').then(
                        (m) => m.FacilityManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'facility-header-management',
                loadComponent: () =>
                    import('./features/portal/facility-management/facility-page-header/facility-page-header.component').then(
                        (m) => m.FacilityPageHeaderComponent // Name of the exported component
                    ),
            },
            {
                path: 'minerals-header-management',
                loadComponent: () =>
                    import('./features/portal/minerals-management/minerals-header-management/minerals-header-management.component').then(
                        (m) => m.MineralsHeaderManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'mineral-list-management',
                loadComponent: () =>
                    import('./features/portal/minerals-management/mineral-list-management/mineral-list-management.component').then(
                        (m) => m.MineralListManagementComponent // Name of the exported component
                    ),
            },

            {
                path: 'licensed-mining-facilities-Years',
                component: LicensedMiningEstablishmentsComponent,
            },
            {
                path: 'mining-facilities-byActivity',
                loadComponent: () =>
                    import('./features/portal/facility-management/mining-facilities-by-activity-component/mining-facilities-by-activity-component.component').then(
                        (m) => m.MiningFacilitiesByActivityComponentComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'mining-secto-workforce-management',
                loadComponent: () =>
                    import('./features/portal/facility-management/mining-sector-workforce-management/mining-sector-workforce-management.component').then(
                        (m) => m.MiningSectorWorkforceManagementComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'mining-facilities-map',
                loadComponent: () =>
                    import('./features/portal/facility-management/mining-facilities-map/mining-facilities-map.component').then(
                        (m) => m.MiningFacilitiesMapComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'news-management',
                loadComponent: () =>
                    import('./features/portal/new-management/new-management.component').then(
                        (m) => m.NewManagementComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'news-details-management',
                loadComponent: () =>
                    import('./features/portal/new-management/news-details-management/news-details-management.component').then(
                        (m) => m.NewsDetailsManagementComponent // Name of the exported component
                    ),
                resolve: {
                    viewBag: newDetailResolver
                }
            }
            ,
            {
                path: 'news-details-management/:id',
                loadComponent: () =>
                    import('./features/portal/new-management/news-details-management/news-details-management.component').then(
                        (m) => m.NewsDetailsManagementComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'minerals-management',
                loadComponent: () =>
                    import('./features/portal/minerals-management/minerals-management.component').then(
                        (m) => m.MineralsManagementComponent // Name of the exported component
                    ),

            }
            ,
            {
                path: 'minerals-details-management',
                loadComponent: () =>
                    import('./features/portal/minerals-management/minerals-details-management/minerals-details-management.component').then(
                        (m) => m.MineralsDetailsManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'minerals-details-management/:id',
                loadComponent: () =>
                    import('./features/portal/minerals-management/minerals-details-management/minerals-details-management.component').then(
                        (m) => m.MineralsDetailsManagementComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'studiesAndResearch-managemnet',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studie-and-research-managemnet.component').then(
                        (m) => m.StudieAndResearchManagemnetComponent // Name of the exported component
                    ),
            },
            {
                path: 'studies-details',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studies-details/studies-details.component').then(
                        (m) => m.StudiesDetailsComponent // Name of the exported component
                    ),
            },
            {
                path: 'category-list',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studies-categories-list/studies-categories-list.component').then(
                        (m) => m.StudiesCategoriesListComponent // Name of the exported component
                    ),
            },
            {
                path: 'studies-details/:id',
                component: StudiesDetailsComponent,
            },
            {
                path: 'studies-category',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studies-category/studies-category.component').then(
                        (m) => m.StudiesCategoryComponent // Name of the exported component
                    ),
            },
            {
                path: 'studies-category/:id',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studies-category/studies-category.component').then(
                        (m) => m.StudiesCategoryComponent // Name of the exported component
                    ),
            },
            {
                path: 'company-management',
                loadComponent: () =>
                    import('./features/portal/company-management/company-management.component').then(
                        (m) => m.CompanyManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'studies-list',
                loadComponent: () =>
                    import('./features/portal/studie-and-research-managemnet/studies-list/studies-list.component').then(
                        (m) => m.StudiesListComponent // Name of the exported component
                    ),
            },
            {
                path: 'page-header-management/:pageId',
                loadComponent: () =>
                    import('./shared/page-header-management/page-header-management.component').then(
                        (m) => m.PageHeaderManagementComponent // Name of the exported component
                    ),
            },
            {
                path: 'inquiriesList',
                loadComponent: () =>
                    import('./features/portal/inquiries-list/inquiries-list.component').then(
                        (m) => m.InquiriesListComponent // Name of the exported component
                    ),
            },
            {
                path: 'raw-materials',
                component: RawMaterialsComponent,
            },

            {
                path: 'investment-opportunities',
                loadComponent: () =>
                    import('./features/portal/investment-opportunities/investment-opportunities.component').then(
                        (m) => m.InvestmentOpportunitiesComponent // Name of the exported component
                    ),
            },
            {
                path: 'investment-opportunities/:id',
                loadComponent: () =>
                    import('./features/portal/investment-opportunities/investment-opportunities.component').then(
                        (m) => m.InvestmentOpportunitiesComponent // Name of the exported component
                    ),
            },
            {
                path: 'investment-opportunities-list',
                loadComponent: () =>
                    import('./features/portal/investment-opportunities/investment-opportunities-list/investment-opportunities-list.component').then(
                        (m) => m.InvestmentOpportunitiesListComponent // Name of the exported component
                    ),
            }
            ,
            {
                path: 'mineralsSectionTwo',
                loadComponent: () =>
                    import('./features/portal/minerals-section-two/minerals-section-two.component').then(
                        (m) => m.MineralsSectionTwoComponent // Name of the exported component
                    ),
            }
        ], canActivate: [hasRoleGuard], data: { roles: ['Admin', 'DataEntry'] }
    },
    {
        path: 'account-management',
        component: AccountManagementComponent,
        canActivate: [hasRoleGuard], data: { roles: ['Admin', 'AccountManager'] }
    },
    {
        path: 'account-management-comapnies',
        component: AccountCompanyManagemenComponent,

        canActivate: [hasRoleGuard], data: { roles: ['Admin', 'AccountManager'] }
    },
    {
        path: 'manage-Accounts',
        component: SignUpComponent,
        canActivate: [hasRoleGuard], data: { roles: ['Admin', 'AccountManager'] }
    },
    {
        path: 'manage-Accounts/:accoutId',
        component: SignUpComponent,
        canActivate: [hasRoleGuard], data: { roles: ['Admin', 'AccountManager'] }
    },
    {
        path: 'all-company-profile',
        component: AllCompanyProfileComponent,


    },
    {
        path: 'company-profile-management',
        component: CompanyProfileManagementComponent,
        canActivate: [hasRoleGuard], data: { roles: ['Company'] }
    },
    {
        path: 'company-profile-management/:id',
        component: CompanyProfileManagementComponent,
        canActivate: [hasRoleGuard], data: { roles: ['Company', 'Admin', 'AccountManager'] }
    },
    {
        path: '',
        component: HomeComponent,
        title: routeTitelResolver as any,
        data: { pageName: 'Home' },
        pathMatch: 'full'
    },
    { path: '**', component: PageNotFoundComponent },

];
