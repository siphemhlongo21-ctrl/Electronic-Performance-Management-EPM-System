import { Component, Input, OnInit } from '@angular/core';
import { IEmployee } from 'src/app/core/models';

@Component({
  selector: 'sd-employee-details',
  templateUrl: './employee-details.component.html',
  styleUrls: ['./employee-details.component.css']
})
export class EmployeeDetailsComponent implements OnInit {
  @Input() employee: IEmployee = null;
  constructor() { }

  ngOnInit() {
  }

}
