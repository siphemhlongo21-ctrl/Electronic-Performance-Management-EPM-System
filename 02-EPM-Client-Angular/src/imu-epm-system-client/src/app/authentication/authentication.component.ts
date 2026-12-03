import { Component, OnInit } from '@angular/core';
import { SigninService } from './signin/signin.service';

@Component({
  selector: 'app-authentication',
  templateUrl: './authentication.component.html',
  styleUrls: ['./authentication.component.css'],
  providers: [SigninService]
})
export class AuthenticationComponent implements OnInit {

  constructor(private _signInService: SigninService) { }

  ngOnInit() {
    let overlayDiv = document.getElementById('overlayLoader');
    overlayDiv.classList.remove('hide');
    this.authorize();
  }

  authorize(): void {
    this._signInService.requestAccessToken();
  }
}
