import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CountryService } from 'src/app/services/country.service';

@Component({
  selector: 'app-country-detail',
  templateUrl: './country-detail.component.html',
  styleUrls: ['./country-detail.component.css']
})
export class CountryDetailComponent implements OnInit {
  country: any;

  constructor(
    private route: ActivatedRoute,
    private service: CountryService,
    private router: Router
  ) {
    const code = this.route.snapshot.paramMap.get('code');
    if (code) {
      this.service.searchByCode(code).subscribe((res: any[]) => {
        this.country = res[0];
      });
    }
  }
  
  ngOnInit() {
    const code = this.route.snapshot.paramMap.get('code');
    if (code) {
      this.service.searchByCode(code).subscribe((res: any[]) => {
  this.country = res[0];
});

    }
  }

 goBack() {
    this.router.navigate(['/countries']);
  }

  currencies() {
    return this.country?.currencies
      ? Object.values(this.country.currencies).map((x:any)=>x.name).join(', ')
      : '-';
  }

  languages() {
    return this.country?.languages
      ? Object.values(this.country.languages).join(', ')
      : '-';
  }
}
