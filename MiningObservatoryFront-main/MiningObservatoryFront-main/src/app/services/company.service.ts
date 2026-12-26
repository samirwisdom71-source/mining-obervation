import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class CompanyService {
  apiUrl = environment.base_url;

  constructor(private Http: HttpClient) { }
  getCompanyProfileById(id: string) {
    return this.Http.get<any>(this.apiUrl + `CompanyProfile/${id}`);
  }
  getCompanyProfileByUserId(id: string) {
    return this.Http.get<any>(this.apiUrl + `CompanyProfile/CompanyAccount/${id}`);
  }
  getCompanyProfileUIByUserId(id: string) {
    return this.Http.get<any>(this.apiUrl + `CompanyProfile/CompanyAccountUI/${id}`);
  }


  updateCompanyProfile(data: any, companyId: number) {
    return this.Http.put(this.apiUrl + `CompanyProfile/${companyId}`, data);
  }

  GetPagedCompanyProfiles(pageNumber: number, pageSize: number) {
    return this.Http.get(this.apiUrl + `CompanyProfile/GetPagedCompanyProfiles?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  GetPagedApprovedCompanyProfiles(pageNumber: number, pageSize: number) {
    return this.Http.get(this.apiUrl + `CompanyProfile/GetPagedApprovedCompanyProfiles?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  CreateInvestmentOpportunities(data: any) {
    return this.Http.post(this.apiUrl + `InvestmentOpportunities`, data);

  }
  getByIdInvestmentOpportunities(id: number) {
    return this.Http.get(this.apiUrl + `InvestmentOpportunities/${id}`);

  }
  getByIdInvestmentOpportunitiesUI(id: number) {
    return this.Http.get(this.apiUrl + `InvestmentOpportunities/InvestmentOpportunitiesUI/${id}`);

  }
  GetPagedInvestmentOpportunities(pageNumber: number, pageSize: number) {
    return this.Http.get(this.apiUrl + `InvestmentOpportunities?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }

  GetPagedApprovedInvestmentOpportunities(pageNumber: number, pageSize: number) {
    return this.Http.get(this.apiUrl + `InvestmentOpportunities/ApprovedInvestmentOpportunities?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  deleteInvestmentOpportunity(id: number) {
    return this.Http.delete(this.apiUrl + `InvestmentOpportunities/${id}`);
  }

  updateInvestmentOpportunities(data: any, id: number) {
    return this.Http.put(this.apiUrl + `InvestmentOpportunities/${id}`, data);
  }
  updateCompanyProfileImage(data: any, companyId: number) {
    return this.Http.put(this.apiUrl + `Auth/UpdateCompanyProfileImage/${companyId}`, data);
  }
  toggleInvestmentOpportunitiesVisibility(id: number, status: boolean) {
    return this.Http.put(this.apiUrl + `InvestmentOpportunities/ToggleInvestmentOpportunitiesVisibility/${id}?status=${status}`, {});
  }
  toggleCompanysVisibility(id: string, status: boolean) {
    return this.Http.put(this.apiUrl + `CompanyProfile/ToggleCompanyVisibility?id=${id}&status=${status}`, {});
  }

}
