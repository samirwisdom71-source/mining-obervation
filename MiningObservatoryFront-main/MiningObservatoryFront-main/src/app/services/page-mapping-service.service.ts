import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class PageMappingService {
  private staticIds: { [key: string]: string } = {
    "MATERIALS_DATA_PAGE": 'MaterialsData',
    "RESEARCH_STUDIES_PAGE": 'ResearchStudies',
    "BUSINESS_SECTORS_PAGE": 'BusinessSectors',
    'MiningFacilityData': 'MiningFacilitySection',
    "AuthorizedMiningFacilitiesPerSector": "AuthorizedMiningFacilitiesPerSector",
    'LogisticsCompaniesDataSectionId': 'LogisticsCompaniesSectionId',
    'MiningSectorWorkforceSectionId': 'MiningSectorWorkforceSectionId',
    "MiningfacilitiesByActivityId": "MiningfacilitiesByActivityId",
    "RawMaterialsId": "RawMaterialsId",
    "MineralsSectionTwo": "MineralsSectionTwo"
  };
  private staticPagesIds: { [key: string]: string } = {
    FacilityManagement: "FacilityManagement",
    Mineralsmanagement: "MineralsManagement",
    studiesAndResearch: "StudiesAndResearch",
    businessAndCompanies: "BusinessAndCompanies"
  };
  constructor() { }


  getStaticId(pageName: string): string | undefined {
    return this.staticIds[pageName];
  }
  getPageStaticId(pageName: string): string | undefined {
    return this.staticPagesIds[pageName];
  }
}
