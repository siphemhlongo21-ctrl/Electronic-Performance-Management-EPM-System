import { Component, OnInit, Input, EventEmitter, OnDestroy } from '@angular/core';
import { IMessage } from './message';

@Component({
  selector: 'sd-message',
  templateUrl: './message.component.html',
  styleUrls: ['./message.component.css']
})
export class EpmMessageComponent implements OnInit, OnDestroy {

  constructor() { }
  @Input() message: IMessage = null;
  ngOnInit() {
  }

  ngOnDestroy(): void {
  }

  dismiss():void{
    this.message = null;
  }
}
