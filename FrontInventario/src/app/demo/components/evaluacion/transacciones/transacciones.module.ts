import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TransaccionesComponent } from './transacciones.component';
import { TransaccionesRoutingModule } from './transacciones-routing.module';
import { FormsModule } from '@angular/forms';
import { CalendarModule } from 'primeng/calendar';
import { ChipsModule } from 'primeng/chips';
import { DropdownModule } from 'primeng/dropdown';
import { InputMaskModule } from 'primeng/inputmask';
import { InputNumberModule } from 'primeng/inputnumber';
import { CascadeSelectModule } from 'primeng/cascadeselect';
import { MultiSelectModule } from 'primeng/multiselect';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { InputTextModule } from 'primeng/inputtext';
import { FieldsetModule } from 'primeng/fieldset';
import { InputSwitchModule } from 'primeng/inputswitch';
import { TableModule } from 'primeng/table';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { OrderListModule } from 'primeng/orderlist';
import { Listbox, ListboxModule } from 'primeng/listbox';
import { ToastModule } from 'primeng/toast';


@NgModule({
	imports: [
		CommonModule,
		FormsModule,
		AutoCompleteModule,
		TransaccionesRoutingModule,

		TableModule,
		CalendarModule,
		ChipsModule,
		DropdownModule,
		InputMaskModule,
		InputNumberModule,
		CascadeSelectModule,
		MultiSelectModule,
		InputTextareaModule,
		InputTextModule,
		InputSwitchModule,
		FieldsetModule,
		OrderListModule,
		ListboxModule,
		ToastModule

	],
	declarations: [TransaccionesComponent]

})
export class TransaccionesModule { }
