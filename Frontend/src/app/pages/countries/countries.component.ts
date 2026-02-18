import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CountryService } from 'src/app/services/country.service';

@Component({
  selector: 'app-countries',
  templateUrl: './countries.component.html',
  styleUrls: ['./countries.component.css']
})
export class CountriesComponent implements OnInit {

  countries: any[] = [];

  searchText: string = '';
  searchType: string = 'all';   

  constructor(
    private service: CountryService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.getAllCountries();
  }

  getAllCountries() {
    this.service.getAllCountries().subscribe({
      next: (res: any[]) => this.countries = res,
      error: () => this.countries = []
    });
  }

  
  openCountry(code: string) {
    this.router.navigate(['/country', code]);
  }

  searchCountries() {

    if (this.searchType === 'all' || !this.searchText.trim()) {
      this.getAllCountries();
      return;
    }

    switch (this.searchType) {

      case 'name':
        this.service.searchByName(this.searchText)
          .subscribe((res: any[]) => {
            this.countries = res;
          });
          
        break;

      case 'code':
  this.service.searchByCode(this.searchText)
    .subscribe(res => {
      this.countries = res;
    });
  break;

      case 'capital':
        this.service.searchByCapital(this.searchText)
          .subscribe((res: any[]) => this.countries = res);
        break;

      case 'currency':
        this.service.searchByCurrency(this.searchText)
          .subscribe((res: any[]) => this.countries = res);
        break;

      case 'language':
        this.service.searchByLanguage(this.searchText)
          .subscribe((res: any[]) => this.countries = res);
        break;

      case 'continent':
        this.service.searchByRegion(this.searchText)
          .subscribe((res: any[]) => this.countries = res);
        break;

      default:
        this.getAllCountries();
    }
  }
}
