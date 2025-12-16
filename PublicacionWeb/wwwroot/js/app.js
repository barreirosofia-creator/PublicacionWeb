const { createApp } = Vue;
const { createRouter, createWebHashHistory } = VueRouter;

const router = createRouter({
    history: createWebHashHistory(),
    routes: [
        { path: '/', component: ListadoPublicaciones },
        { path: '/nueva', component: CrearPublicacion },
        { path: '/editar/:id', component: EditarPublicacion }
    ]
});

const app = createApp({});

app.use(router);

app.mount('#app');
