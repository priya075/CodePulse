import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { validate } from '@angular/forms/signals';

@Component({
  selector: 'app-add-category',
  imports: [ReactiveFormsModule],
  templateUrl: './add-category.html',
  styleUrl: './add-category.css',
})
export class AddCategory {
  addCategoryFormsModule = new FormGroup({
    name: new FormControl<string>('',
      {
        nonNullable:true ,
       validators:[
        Validators.required,
        Validators.maxLength(100)
       ]
      }),

    urlHandle: new FormControl<string>('',
      {
        nonNullable:true,
        validators:[
          Validators.required,
          Validators.maxLength(200)
        ]
      })
  })

  get nameFormControl(){
    return this.addCategoryFormsModule.controls.name;
  }

  get urlHandleFormControl(){
    return this.addCategoryFormsModule.controls.urlHandle;
  }

  onSubmit()
  {
    console.log(this.addCategoryFormsModule.getRawValue());
  }
}
