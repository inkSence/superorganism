shader_type canvas_item;
render_mode unshaded;

float hash_grain(vec2 cell) {
	vec3 p = fract(vec3(cell.xyx) * 0.1031);
	p += dot(p, p.yzx + 33.33);
	return fract((p.x + p.y) * p.z);
}

void fragment() {
	float opening = texture(TEXTURE, UV).a;
	vec2 grain_position = UV / TEXTURE_PIXEL_SIZE * 5.0;
	vec2 grain_footprint = fwidth(grain_position);
	float grain_visibility = 1.0 - smoothstep(0.60, 1.45, max(grain_footprint.x, grain_footprint.y));
	COLOR = vec4(0.0);
	if (opening > 0.0) {
		// Shade the slopes of the existing passage mask while keeping its opacity.
		vec2 light_offset = TEXTURE_PIXEL_SIZE * vec2(0.59, 0.82);
		float facing = texture(TEXTURE, UV - light_offset).a - texture(TEXTURE, UV + light_offset).a;
		float wall = smoothstep(0.15, 0.68, abs(facing));
		vec3 interior = vec3(0.134, 0.102, 0.080);
		vec3 rim = mix(vec3(0.214, 0.156, 0.111), vec3(0.331, 0.238, 0.159), step(facing, 0.0));
		float grain = (hash_grain(floor(grain_position)) - 0.5) * mix(0.015, 0.039, wall) * grain_visibility;
		COLOR = vec4(mix(interior, rim, wall) + grain, opening);
	}
}
