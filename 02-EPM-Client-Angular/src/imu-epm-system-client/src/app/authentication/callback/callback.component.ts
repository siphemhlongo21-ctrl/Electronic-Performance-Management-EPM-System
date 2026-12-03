import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { SigninService } from '../signin/signin.service';

@Component({
  selector: 'app-callback',
  templateUrl: './callback.component.html',
  styleUrls: ['./callback.component.css'],
  providers: [ SigninService ]
})
export class CallbackComponent implements OnInit {

  constructor(private router: Router
    , private signInService: SigninService) { }

  ngOnInit() {
    this.signInService.storeAccessToken(this.router.url);
    this.router.navigate(['/dashboard']);
  }

}
