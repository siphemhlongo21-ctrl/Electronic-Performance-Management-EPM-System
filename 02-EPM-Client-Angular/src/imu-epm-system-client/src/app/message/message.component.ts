import { Component, OnInit, Input, ChangeDetectorRef, OnDestroy } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { Message, messageType } from '../models';

@Component({
    selector: 'app-message',
    templateUrl: 'message.component.html',
})
export class MessageComponent implements OnInit, OnDestroy {

    _errorMessages: string[] = null;
    _successMessage: string = null;
    _warningMessage: string = null;
    _informationMessage: string = null;
    @Input() message: Observable<Message>;
    @Input() clearMessage: Observable<boolean>;
    messageSubscription: Subscription;
    constructor(private ref: ChangeDetectorRef) { }

    ngOnInit() {
        if (this.clearMessage) {
            this.clearMessage.subscribe(clear => {
                if (clear) this.dissmissMessages();
            });
        }   


        this.messageSubscription = this.message.subscribe((message: Message) => {
            this.displayMessage(message);
        });
    }

    ngOnDestroy(): void {
       
        if (this.messageSubscription) {
            this.messageSubscription.unsubscribe();
        }
    }
    displayMessage(message: Message) {

        this.dissmissMessages();
        switch (message.messageType) {
            case messageType.Error:
                this._errorMessages = <string[]>message.message;
                break;
            case messageType.Information:
                this._informationMessage = <string>message.message;
                break;
            case messageType.Success:
                if (message.message == '') this.dissmissMessages();
                this._successMessage = <string>message.message;
                break;
            case messageType.Warning:
                this._warningMessage = <string>message.message;
                break;
        }
        this.ref.detectChanges();
    }

    dissmissMessages() {
        this._informationMessage = null;
        this._errorMessages = null;
        this._warningMessage = null;
        this._successMessage = null;
    }
}