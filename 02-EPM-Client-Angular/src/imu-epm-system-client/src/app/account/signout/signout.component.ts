import { Component, OnInit } from '@angular/core';
import { constants } from 'src/app/models';

@Component({
  selector: 'app-signout',
  templateUrl: 'signout.component.html'
})
export class SignoutComponent implements OnInit {

  constructor() { }

  ngOnInit(): void {
    localStorage.removeItem(constants.authorization);
  }

}
