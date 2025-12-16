const EditarPublicacion = {
    template: `
    <div class="container mt-4">
        <div class="card shadow-sm">
            <div class="card-body">
                <h3 class="card-title mb-4">Editar publicación</h3>

                <div v-if="pub">
                    <div class="mb-3">
                        <label class="form-label">Tipo de propiedad</label>
                        <input v-model="pub.tipoPropiedad" class="form-control">
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Tipo de operación</label>
                        <input v-model="pub.tipoOperacion" class="form-control">
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Descripción</label>
                        <textarea v-model="pub.descripcion" class="form-control" rows="3"></textarea>
                    </div>

                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Ambientes</label>
                            <input type="number" v-model.number="pub.ambientes" class="form-control">
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Metros cuadrados</label>
                            <input type="number" v-model.number="pub.metrosCuadrados" class="form-control">
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Antigüedad</label>
                            <input type="number" v-model.number="pub.antiguedad" class="form-control">
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Coordenadas</label>
                        <input v-model="pub.coordenadas" class="form-control">
                        <div class="form-text">Opcional. Formato: latitud,longitud</div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Imágenes</label>
                        <input type="file" multiple @change="cargarImagenes" class="form-control">
                        <div class="mt-2 d-flex flex-wrap">
                            <div v-for="(img, index) in pub.imagenes" :key="index" class="position-relative me-2 mb-2" style="height:100px;">
                                <img :src="img" class="img-thumbnail h-100">
                                <button type="button" class="btn btn-sm btn-danger position-absolute top-0 end-0"
                                        @click="eliminarImagen(index)">x</button>
                            </div>
                        </div>
                    </div>

                    <div class="d-flex justify-content-end gap-2">
                        <button class="btn btn-outline-secondary" @click="$router.back()">Cancelar</button>
                        <button class="btn btn-primary px-4" @click="guardar">Guardar cambios</button>
                    </div>
                </div>

                <div v-else class="text-muted">
                    Cargando publicación...
                </div>
            </div>
        </div>
    </div>
    `,
    data() {
        return { pub: null };
    },
    async mounted() {
        const id = this.$route.params.id;
        const response = await fetch(`${API_BASE_URL}/publicaciones/${id}`);
        if (!response.ok) { alert('Publicación no encontrada'); this.$router.push('/'); return; }
        this.pub = await response.json();
    },
    methods: {
        cargarImagenes(event) {
            const archivos = event.target.files;
            for (let i = 0; i < archivos.length; i++) {
                const reader = new FileReader();
                reader.onload = (e) => this.pub.imagenes.push(e.target.result);
                reader.readAsDataURL(archivos[i]);
            }
        },
        eliminarImagen(index) {
            this.pub.imagenes.splice(index, 1);
        },
        async guardar() {
            await fetch(`${API_BASE_URL}/publicaciones/${this.pub.id}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(this.pub)
            });
            this.$router.push('/');
        }
    }
};
