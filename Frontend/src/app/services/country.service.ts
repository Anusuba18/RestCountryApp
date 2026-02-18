import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CountryService {

  private baseUrl = 'http://localhost:5057/api/Country';
  //private url='https://restcountries.com/v3.1';

  constructor(private http: HttpClient) {}
  getAllCountries(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/all?fields=name,capital,region,languages,currencies,cca3,flags`);
  }
  searchByName(name: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/name/${name}`);
  }
  searchByCode(code: string): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/alpha/${code}`);
  }
  searchByCapital(capital: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/capital/${capital}`);
  }
  searchByCurrency(currency: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/currency/${currency}`);
  }
  searchByLanguage(lang: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/lang/${lang}`);
  }
  searchByRegion(region: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/region/${region}`);
  }
}