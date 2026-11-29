shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;

uniform vec4 trail_colour : source_color;
uniform float opacity = 0.57;

void fragment() {
	float strength = smoothstep(0.0, 1.0, COLOR.a);
	ALBEDO = mix(trail_colour.rgb, vec3(0.83, 1.0, 0.94), strength * 0.35);
	ALPHA = strength * opacity;
}
