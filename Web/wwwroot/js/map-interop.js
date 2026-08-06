window.mapInterop = {
    _maps: {},
    _markers: {},

    initMap: function (elementId, lat, lng, zoom) {
        if (this._maps[elementId]) {
            this._maps[elementId].remove();
        }
        const map = L.map(elementId).setView([lat, lng], zoom);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
            maxZoom: 19
        }).addTo(map);
        this._maps[elementId] = map;
        this._markers[elementId] = {};
        return true;
    },

    addVehicleMarker: function (elementId, id, lat, lng, label, color) {
        const map = this._maps[elementId];
        if (!map) return false;

        const icon = L.divIcon({
            className: 'vehicle-marker',
            html: `<div style="background:${color || '#1a73e8'};color:#fff;padding:4px 8px;border-radius:12px;font-size:11px;font-weight:600;white-space:nowrap;box-shadow:0 2px 6px rgba(0,0,0,0.3);border:2px solid #fff;">${label}</div>`,
            iconSize: null,
            iconAnchor: [40, 15]
        });

        const marker = L.marker([lat, lng], { icon: icon })
            .addTo(map)
            .bindPopup(`<b>${label}</b><br>Lat: ${lat.toFixed(6)}<br>Lng: ${lng.toFixed(6)}`);

        this._markers[elementId][id] = marker;
        return true;
    },

    updateVehicleMarker: function (elementId, id, lat, lng) {
        const markers = this._markers[elementId];
        if (!markers || !markers[id]) return false;
        markers[id].setLatLng([lat, lng]);
        return true;
    },

    removeVehicleMarker: function (elementId, id) {
        const markers = this._markers[elementId];
        if (!markers || !markers[id]) return false;
        this._maps[elementId].removeLayer(markers[id]);
        delete markers[id];
        return true;
    },

    showRoute: function (elementId, points, color) {
        const map = this._maps[elementId];
        if (!map || !points || points.length === 0) return false;

        const latlngs = points.map(p => [p.latitude, p.longitude]);
        const polyline = L.polyline(latlngs, { color: color || '#1a73e8', weight: 4, opacity: 0.8 }).addTo(map);

        // Start/End markers
        if (latlngs.length > 0) {
            L.circleMarker(latlngs[0], { radius: 8, color: '#1e8e3e', fillColor: '#1e8e3e', fillOpacity: 1 })
                .addTo(map).bindPopup('Início');
            L.circleMarker(latlngs[latlngs.length - 1], { radius: 8, color: '#d93025', fillColor: '#d93025', fillOpacity: 1 })
                .addTo(map).bindPopup('Fim');
        }

        map.fitBounds(polyline.getBounds(), { padding: [30, 30] });
        return true;
    },

    fitBounds: function (elementId) {
        const map = this._maps[elementId];
        const markers = this._markers[elementId];
        if (!map || !markers) return false;

        const group = [];
        for (const id in markers) {
            group.push(markers[id].getLatLng());
        }
        if (group.length > 0) {
            map.fitBounds(L.latLngBounds(group), { padding: [30, 30], maxZoom: 15 });
        }
        return true;
    },

    invalidateSize: function (elementId) {
        const map = this._maps[elementId];
        if (map) map.invalidateSize();
    },

    destroyMap: function (elementId) {
        if (this._maps[elementId]) {
            this._maps[elementId].remove();
            delete this._maps[elementId];
            delete this._markers[elementId];
        }
    }
};
