shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_disabled;

uniform float cut_z = 10.002;
uniform bool cut_face = false;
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
	float height = world_point.y + 0.18 * sin(world_point.x * 1.35) + 0.14 * cos(world_point.z * 1.67);
	float band = sin(height * 5.5 + sin(world_point.x * 0.72)) * 0.5 + 0.5;
	float fine = grain((world_point.xy + world_point.z * vec2(0.37, 0.43)) * 29.0);
	float coarse = sin(world_point.x * 3.8 + world_point.z * 2.5 + sin(height * 5.1))
		* cos(world_point.z * 4.2 - height * 3.6) * 0.5 + 0.5;
	vec3 soil = mix(vec3(0.255, 0.148, 0.096), vec3(0.49, 0.323, 0.207), smoothstep(0.8, 8.0, height));
	soil *= 0.70 + 0.23 * band + 0.20 * fine + 0.23 * coarse;
	float grass = smoothstep(9.21, 9.42, world_point.y + 0.045 * sin(world_point.x * 2.7 + world_point.z * 3.0));
	soil = mix(soil, vec3(0.22, 0.29, 0.13) * (0.7 + fine * 0.4), grass * 0.85);
	// Vertex colours describe the walls bounding the actual air cells.
	float contact = smoothstep(0.0, 0.58, COLOR.g);
	vec3 gallery = mix(vec3(0.33, 0.24, 0.17), vec3(0.57, 0.45, 0.33), band * 0.4 + fine * 0.25 + coarse * 0.35);
	gallery *= mix(1.18, 0.51, contact);
	ALBEDO = mix(soil * (cut_face ? 1.02 : 1.08), gallery, COLOR.r);
	ALBEDO = mix(ALBEDO, ALBEDO * vec3(1.42, 1.26, 1.07), COLOR.b * (0.36 + fine * 0.55));
	ROUGHNESS = 1.0;
}
