import { Injectable } from '@angular/core';
import { DirectionService } from './direction.service';
import { of, switchMap } from 'rxjs';
const titelsEn = {
  "Home": "Home",
  "facilities": "Mining Facilities",
  "news": "News",
  "investment-opportunities-details": "Investment Opportunities Details",
  "new-details": "New Details",
  "material-data": "Material Data",
  "studies-research": "Studies and Research",
  "business-sector": "Business Sector",
  "login": "Login",


} as {
  [key: string]: string;
}

const titelsAr = {
  "Home": "الرئيسية",
  "facilities": " بيانات المنشآت ",
  "news": "الأخبار",
  "investment-opportunities-details": "تفاصيل الفرصة الاستثمارية",
  "new-details": "تفاصيل الخبر",
  "material-data": "بيانات المواد",
  "studies-research": "الدراسات والبحوث",
  "business-sector": "قطاع الشركات ",
  "login": "تسجيل الدخول",

} as {
  [key: string]: string;
}
@Injectable({
  providedIn: 'root'
})
export class PageTitleServiceService {
  constructor(private directionService: DirectionService) { }
  getPageTitle(pageName: string) {
    return this.directionService.direction$.pipe(switchMap((x: any) => {
      if (x == 'rtl') {
        return of(titelsAr[pageName])
      } else {
        return of(titelsEn[pageName])
      }
    }))
  }
}
