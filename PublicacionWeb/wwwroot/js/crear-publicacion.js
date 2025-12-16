const CrearPublicacion = {
    template: `
    <div class="container mt-4">
        <div class="card shadow-sm">
            <div class="card-body">
                <h3 class="card-title mb-4">Nueva publicación</h3>

                <div class="mb-3">
                    <label class="form-label">Tipo de propiedad</label>
                    <input v-model="pub.tipoPropiedad" class="form-control" placeholder="Casa, Departamento, PH">
                </div>

                <div class="mb-3">
                    <label class="form-label">Tipo de operación</label>
                    <input v-model="pub.tipoOperacion" class="form-control" placeholder="Venta o Alquiler">
                </div>

                <div class="mb-3">
                    <label class="form-label">Descripción</label>
                    <textarea v-model="pub.descripcion" class="form-control" rows="3" placeholder="Descripción de la propiedad"></textarea>
                </div>

                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Ambientes</label>
                        <input v-model.number="pub.ambientes" type="number" class="form-control" min="0">
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Metros cuadrados</label>
                        <input v-model.number="pub.metrosCuadrados" type="number" class="form-control" min="0">
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Antigüedad (años)</label>
                        <input v-model.number="pub.antiguedad" type="number" class="form-control" min="0">
                    </div>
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

                <div class="mb-4">
                    <label class="form-label">Coordenadas</label>
                    <input v-model="pub.coordenadas" class="form-control" placeholder="-34.607917,-58.369229">
                    <div class="form-text">Opcional. Formato: latitud,longitud</div>
                </div>

                <div class="d-flex justify-content-end">
                    <button class="btn btn-primary px-4" @click="guardar">Guardar</button>
                </div>
            </div>
        </div>
    </div>
    `,
    data() {
        return {
            pub: {
                tipoPropiedad: '',
                tipoOperacion: '',
                descripcion: '',
                ambientes: 0,
                metrosCuadrados: 0,
                antiguedad: 0,
                coordenadas: '',
                imagenes: []
            }
        };
    },
    methods: {
        cargarImagenes(event) {
            const archivos = event.target.files;
            for (let i = 0; i < archivos.length; i++) {
                const reader = new FileReader();
                reader.onload = (e) => {
                    this.pub.imagenes.push(e.target.result);
                };
                reader.readAsDataURL(archivos[i]);
            }
        },
        eliminarImagen(index) {
            this.pub.imagenes.splice(index, 1);
        },
        async guardar() {
            const response = await fetch(`${API_BASE_URL}/publicaciones`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(this.pub)
            });
            if (!response.ok) {
                alert('Error al guardar');
                return;
            }

            this.$router.push('/');
        }
    }
};
