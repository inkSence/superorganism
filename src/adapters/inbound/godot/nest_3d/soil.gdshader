shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_disabled;

uniform float cut_z = 10.002;
uniform bool cut_face = false;
uniform float ground_height = 9.5;
uniform vec2 horizon_depths = vec2(0.36, 1.85);
uniform float horizon_blend = 0.38;
uniform float grain_scale = 27.0;
uniform float contact_strength = 0.49;
varying vec3 world_point;

void vertex() {
	world_point = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

float hash3(vec3 point) {
	return fract(sin(dot(point, vec3(127.1, 311.7, 74.7))) * 43758.5453);
}

float grain(vec2 point) {
	vec2 cell = floor(point);
	vec2 offset = smoothstep(vec2(0.0), vec2(1.0), fract(point));
	float low = mix(hash3(vec3(cell, 0.0)), hash3(vec3(cell + vec2(1.0, 0.0), 0.0)), offset.x);
	float high = mix(hash3(vec3(cell + vec2(0.0, 1.0), 0.0)), hash3(vec3(cell + vec2(1.0, 1.0), 0.0)), offset.x);
	return mix(low, high, offset.y);
}

void fragment() {
	if (world_point.z > cut_z) {
		discard;
	}
	vec2 sample_point = world_point.xy + world_point.z * vec2(0.37, 0.43);
	float coarse = grain(sample_point * 3.4);
	float fine = grain(sample_point * grain_scale);
	float depth = ground_height - world_point.y + 0.25 * (coarse - 0.5)
		+ 0.28 * (grain(world_point.xz * 1.3) - 0.5);
	vec3 humus = vec3(0.23, 0.16, 0.112);
	vec3 topsoil = vec3(0.37, 0.255, 0.171);
	vec3 subsoil = vec3(0.51, 0.369, 0.235);
	vec3 soil = mix(humus, topsoil, smoothstep(horizon_depths.x - horizon_blend, horizon_depths.x + horizon_blend, depth));
	soil = mix(soil, subsoil, smoothstep(horizon_depths.y - horizon_blend, horizon_depths.y + horizon_blend, depth));
	soil *= 0.74 + 0.31 * coarse + 0.22 * fine + 0.16 * smoothstep(0.82, 0.98, fine);
	float grass = 1.0 - smoothstep(0.04, 0.14, depth);
	soil = mix(soil, vec3(0.22, 0.29, 0.13) * (0.7 + fine * 0.4), grass * 0.68);
	// Vertex colours describe the walls bounding the actual air cells.
	float contact = smoothstep(0.0, 0.58, COLOR.g);
	vec3 gallery = mix(soil, vec3(0.57, 0.45, 0.33), 0.32 + coarse * 0.17);
	gallery *= 1.12 - contact_strength * contact;
	ALBEDO = mix(soil * (cut_face ? 1.02 : 1.08), gallery, COLOR.r);
	ALBEDO = mix(ALBEDO, ALBEDO * vec3(1.42, 1.26, 1.07), COLOR.b * (0.36 + fine * 0.55));
	ROUGHNESS = 1.0;
}
