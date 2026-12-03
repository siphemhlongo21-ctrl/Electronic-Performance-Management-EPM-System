import { Component, Output, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { IMessage } from 'src/app/core/models';
import { ActivateService } from './activate.service';

@Component({
  templateUrl: 'activate.component.html',
  providers: [ActivateService]
})
export class ActivateComponent implements OnInit {
  @Output() _message: IMessage = null;
  _token: string;
  _isActive: boolean = null;
  constructor(private route: ActivatedRoute
    , private _activateService: ActivateService) { }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['token'] != null && params['token'] != typeof 'undefined') {
        this._token = params['token'];
        this.activateAccount(this._token);
      }
    });
  }

  activateAccount(token: string) {
    this._activateService.activate(token).subscribe(() => this._isActive = true
      , () => {
        this._isActive = false;
      });
  }

}
