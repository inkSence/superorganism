shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_disabled;

uniform float cut_z = 10.002;
uniform bool cut_face = false;
uniform bool shallow = false;
varying vec3 world_point;

void vertex() {
	world_point = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

float hash3(vec3 point) {
	return fract(sin(dot(point, vec3(127.1, 311.7, 74.7))) * 43758.5453);
}

void fragment() {
	if (world_point.z > cut_z) {
		discard;
	}
	float height = world_point.y + 0.18 * sin(world_point.x * 1.35) + 0.14 * cos(world_point.z * 1.67);
	float band = sin(height * 5.5 + sin(world_point.x * 0.72)) * 0.5 + 0.5;
	float fine = hash3(floor(world_point * 26.0));
	float coarse = sin(world_point.x * 3.8 + world_point.z * 2.5 + sin(height * 5.1))
		* cos(world_point.z * 4.2 - height * 3.6) * 0.5 + 0.5;
	vec3 soil = mix(vec3(0.255, 0.148, 0.096), vec3(0.49, 0.323, 0.207), smoothstep(0.8, 8.0, height));
	soil *= 0.70 + 0.23 * band + 0.20 * fine + 0.23 * coarse;
	float grass = smoothstep(9.21, 9.42, world_point.y + 0.045 * sin(world_point.x * 2.7 + world_point.z * 3.0));
	soil = mix(soil, vec3(0.22, 0.29, 0.13) * (0.7 + fine * 0.4), grass * 0.85);
	// The exposed rear wall of the shallow gallery provides a warm backdrop.
	float rear_wall = (shallow && !cut_face) ? 1.0 - smoothstep(0.63, 0.85, world_point.z) : 0.0;
	vec3 gallery = mix(vec3(0.49, 0.31, 0.20), vec3(0.73, 0.52, 0.35), band * 0.45 + fine * 0.30 + coarse * 0.25);
	ALBEDO = mix(soil * (cut_face ? 0.77 : 1.07), gallery, rear_wall);
	ROUGHNESS = 1.0;
}
