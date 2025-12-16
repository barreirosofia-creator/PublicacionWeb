
const ListadoPublicaciones = {
    template: `
    <div>
        <router-link to="/nueva" class="btn btn-success mb-3">
            Nueva publicación
        </router-link>

        <table class="table table-striped table-bordered">
            <thead class="table-dark">
                <tr>
                    <th>Tipo</th>
                    <th>Operación</th>
                    <th>Descripción</th>
                    <th>Ambientes</th>
                    <th>M2</th>
                    <th>Antigüedad</th>
                    <th>Coordenadas</th>
                    <th>Imágenes</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="pub in publicaciones" :key="pub.id">
                    <td>{{ pub.tipoPropiedad }}</td>
                    <td>{{ pub.tipoOperacion }}</td>
                    <td>{{ pub.descripcion }}</td>
                    <td>{{ pub.ambientes }}</td>
                    <td>{{ pub.metrosCuadrados }}</td>
                    <td>{{ pub.antiguedad }}</td>
                    <td>{{ pub.coordenadas || '-' }}</td>
                    <td>
                        <div class="d-flex flex-wrap">
                            <img v-for="(img, i) in pub.imagenes" :key="i" :src="img"
                                class="img-thumbnail me-1 mb-1" style="height:50px;">
                        </div>
                    </td>
                    <td>
                        <button class="btn btn-warning btn-sm"
                                @click="$router.push('/editar/' + pub.id)">
                            Editar
                        </button>
                        <button class="btn btn-danger btn-sm ms-1"
                                @click="eliminar(pub.id)">
                            Eliminar
                        </button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    `,
    data() {
        return {
            publicaciones: []
        };
    },
    async mounted() {
        await this.cargarPublicaciones();
    },
    methods: {
        async cargarPublicaciones() {
            const response = await fetch(`${API_BASE_URL}/publicaciones`);
            this.publicaciones = await response.json();
        },
        async eliminar(id) {
            if (!confirm("¿Estás seguro de eliminar esta publicación?")) return;

            const response = await fetch(`${API_BASE_URL}/publicaciones/${id}`, {
                method: 'DELETE'
            });
            if (!response.ok) {
                alert("Error al eliminar la publicación");
                return;
            }

            this.publicaciones = this.publicaciones.filter(p => p.id !== id);
        }
    }

};

