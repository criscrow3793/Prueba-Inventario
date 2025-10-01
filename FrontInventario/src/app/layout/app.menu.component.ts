import { OnInit } from '@angular/core';
import { Component } from '@angular/core';
import { LayoutService } from './service/app.layout.service';

@Component({
    selector: 'app-menu',
    templateUrl: './app.menu.component.html'
})
export class AppMenuComponent implements OnInit {

    model: any[] = [];

    constructor(public layoutService: LayoutService) { }

    ngOnInit() {
        this.model = [
            {
                label: 'Menu',
                icon: 'pi pi-fw pi-briefcase',
                items: [
                    {
                        label: 'Inventario',
                        icon: 'pi pi-home',
                        items: [
                            {
                                label: 'Ingreso de productos',
                                icon: 'pi pi-bars',
                                routerLink: ['/evaluacion/productos']
                            },
                            {
                                label: 'Transacciones',
                                icon: 'pi pi-money-bill',
                                routerLink: ['/evaluacion/transacciones']
                            },

                        ]
                    },
                   
                ]
            },



        ];
    }
}
