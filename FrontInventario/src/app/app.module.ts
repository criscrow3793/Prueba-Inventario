import { NgModule } from '@angular/core';
import { HashLocationStrategy, LocationStrategy } from '@angular/common';
import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';
import { AppLayoutModule } from './layout/app.layout.module';
import { NotfoundComponent } from './demo/components/notfound/notfound.component';
import { ProductService } from './demo/service/product.service';
import { CountryService } from './demo/service/country.service';
import { CustomerService } from './demo/service/customer.service';
import { EventService } from './demo/service/event.service';
import { IconService } from './demo/service/icon.service';
import { NodeService } from './demo/service/node.service';
import { PhotoService } from './demo/service/photo.service';
import { LoginComponent } from './components/login/login.component';
import { PrimengModule } from './primeng/primeng.module';
import { Fieldset } from 'primeng/fieldset';


@NgModule({
    declarations: [
        AppComponent, NotfoundComponent, LoginComponent
    ],
    imports: [
        AppRoutingModule,
        AppLayoutModule,
        PrimengModule,
        
    ],
    providers: [
        //{ provide: LocationStrategy, useClass: HashLocationStrategy },//tiene un hashtag en la ruta
        CountryService, CustomerService, EventService, IconService, NodeService,
        PhotoService, ProductService
    ],
    bootstrap: [AppComponent]
})
export class AppModule { }
