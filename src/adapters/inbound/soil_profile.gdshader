shader_type canvas_item;
render_mode unshaded;

float hash_grain(vec2 cell) {
	vec3 p = fract(vec3(cell.xyx) * 0.1031);
	p += dot(p, p.yzx + 33.33);
	return fract((p.x + p.y) * p.z);
}

float soil_noise(vec2 position) {
	vec2 cell = floor(position);
	vec2 fraction = fract(position);
	vec2 weight = fraction * fraction * (3.0 - 2.0 * fraction);
	float low = mix(hash_grain(cell), hash_grain(cell + vec2(1.0, 0.0)), weight.x);
	float high = mix(hash_grain(cell + vec2(0.0, 1.0)), hash_grain(cell + vec2(1.0)), weight.x);
	return mix(low, high, weight.y);
}

void fragment() {
	vec2 point = UV * vec2(96.0, 36.0);
	float broad = soil_noise(point * vec2(0.20, 0.30));
	float medium = soil_noise(point * vec2(0.97, 1.45) + 13.0);
	float fine = soil_noise(point * vec2(5.1, 6.7) + 29.0);
	float grade = (broad - 0.5) * 0.19 + (medium - 0.5) * 0.055;

	// Dark litter and humus give way to a rusty mineral horizon and weathered stone.
	vec3 litter = vec3(0.13, 0.109, 0.075);
	vec3 humus = vec3(0.277, 0.196, 0.126);
	vec3 mineral = vec3(0.50, 0.347, 0.23);
	vec3 parent_material = vec3(0.453, 0.374, 0.302);
	float depth = UV.y + grade;
	vec3 soil = mix(litter, humus, smoothstep(0.0, 0.095, UV.y + grade * 0.24));
	soil = mix(soil, mineral, smoothstep(0.095, 0.44, depth));
	soil = mix(soil, parent_material, smoothstep(0.54, 0.92, depth));

	float clod = smoothstep(0.29, 0.69, medium * 0.78 + fine * 0.22);
	float cavity = (1.0 - smoothstep(0.0, 0.36, medium * 0.72 + fine * 0.28));
	vec2 grain_position = point * 23.0;
	vec2 grain_footprint = fwidth(grain_position);
	float grain_visibility = 1.0 - smoothstep(0.60, 1.45, max(grain_footprint.x, grain_footprint.y));
	float speck = hash_grain(floor(grain_position));
	float texture_amount = 0.78 + 0.20 * clod - 0.22 * cavity + 0.26 * broad + 0.095 * fine;
	vec3 grit = vec3(0.06, 0.044, 0.030) * (speck - 0.53) * grain_visibility;
	COLOR = vec4(soil * texture_amount + grit, 1.0);
}
