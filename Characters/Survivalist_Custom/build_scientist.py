import bpy, bmesh, math
from mathutils import Vector
from mathutils.kdtree import KDTree
from sv_common import *


def run():
    O = bpy.data.objects
    keep = {"SK_Military_Head1": "Scn_Head", "SK_Military_Male_Arms1": "Scn_Arms", "SK_Military_Shirt3": "Scn_Uniform",
            "SK_Military_Pants2": "Scn_Trousers", "SK_Military_Boots3": "Scn_Shoes"}
    for o in list(O):
        if o.type == 'MESH' and o.name not in keep:
            bpy.data.objects.remove(o, do_unlink=True)
    for old, new in keep.items():
        O[old].name = new
        O[new].data.name = new
    shirt, pants = O["Scn_Uniform"], O["Scn_Trousers"]

    # --- materials (flat colours; head/eyes/arms keep their original skin materials) ---
    set_mat(shirt, mat("Sv_Uniform", (0.05, 0.22, 0.27), 0.7))
    set_mat(pants, mat("Sv_Trousers", (0.04, 0.05, 0.08), 0.75))
    set_mat(O["Scn_Shoes"], mat("Sv_Shoes", (0.03, 0.03, 0.035), 0.5))

    # --- lab coat: offset copy of the shirt + skirt extruded to mid-thigh ---
    me = shirt.data.copy()
    me.name = "Scn_LabCoat"
    coat = bpy.data.objects.new("Scn_LabCoat", me)
    link(coat)
    for g in shirt.vertex_groups:
        coat.vertex_groups.new(name=g.name)
    pants_names = [g.name for g in pants.vertex_groups]
    for n in pants_names:
        if n not in coat.vertex_groups:
            coat.vertex_groups.new(name=n)
    idx = {g.name: g.index for g in coat.vertex_groups}
    pidx = {g.index: g.name for g in pants.vertex_groups}

    kd = KDTree(len(pants.data.vertices))
    for v in pants.data.vertices:
        kd.insert(v.co, v.index)
    kd.balance()

    bm = bmesh.new()
    bm.from_mesh(me)
    bm.normal_update()
    dl = bm.verts.layers.deform.verify()
    for v in bm.verts:
        v.co += v.normal * 0.014
    # --- skirt: lofted open tube below the coat hem, front slit, weights blended to the thighs ---
    hemv = [v for v in bm.verts if 0.96 < v.co.z < 1.04 and abs(v.co.x) < 0.32]
    xmax = max(abs(v.co.x) for v in hemv)
    ymin = min(v.co.y for v in hemv)
    ymax = max(v.co.y for v in hemv)
    cx, cy = 0.0, (ymin + ymax) / 2
    rx, ry = xmax, (ymax - ymin) / 2
    torso_kd = KDTree(len(hemv))
    for i, v in enumerate(hemv):
        torso_kd.insert(v.co, i)
    torso_kd.balance()
    torso_w = [{gi: w for gi, w in v[dl].items()} for v in hemv]
    rings = [(1.04, 1.00, 0.0), (0.96, 1.03, 0.12), (0.88, 1.07, 0.30), (0.80, 1.10, 0.50), (0.72, 1.12, 0.70)]
    N = 36
    sb = bmesh.new()
    sdl = sb.verts.layers.deform.verify()
    grid = []
    for (z, sc, a) in rings:
        row = []
        for i in range(N):
            th = 2 * math.pi * i / N
            p = Vector((cx + rx * sc * math.cos(th), cy + ry * sc * math.sin(th), z))
            v = sb.verts.new(p)
            _, ti, _ = torso_kd.find(Vector((p.x, p.y, 1.0)))
            w = dict(torso_w[ti])
            _, pi, _ = kd.find(p)
            pv = pants.data.vertices[pi]
            new = {gi: ww * (1 - a) for gi, ww in w.items()}
            for g in pv.groups:
                ci = idx[pidx[g.group]]
                new[ci] = new.get(ci, 0.0) + g.weight * a
            for gi, ww in new.items():
                v[sdl][gi] = ww
            row.append(v)
        grid.append(row)
    for r in range(len(rings) - 1):
        for i in range(N):
            j = (i + 1) % N
            mx = (grid[r][i].co.x + grid[r][j].co.x) / 2
            my = (grid[r][i].co.y + grid[r][j].co.y) / 2
            if abs(mx) < 0.045 and my < cy:
                continue    # front slit
            sb.faces.new((grid[r][i], grid[r][j], grid[r + 1][j], grid[r + 1][i]))
    bmesh.ops.recalc_face_normals(sb, faces=sb.faces)
    skirt_me = bpy.data.meshes.new("Scn_LabCoatSkirt")
    sb.to_mesh(skirt_me)
    sb.free()
    skirt = bpy.data.objects.new("Scn_LabCoatSkirt", skirt_me)
    link(skirt)
    for g in coat.vertex_groups:
        skirt.vertex_groups.new(name=g.name)
    for p in skirt_me.polygons:
        p.use_smooth = True
    skirt.modifiers.new("Solid", 'SOLIDIFY').thickness = 0.008
    bpy.ops.object.select_all(action='DESELECT')
    skirt.select_set(True)
    bpy.context.view_layer.objects.active = skirt
    bpy.ops.object.modifier_apply(modifier="Solid")
    bm.to_mesh(me)
    bm.free()
    for p in me.polygons:
        p.use_smooth = True
    bpy.ops.object.select_all(action='DESELECT')
    coat.select_set(True)
    skirt.select_set(True)
    bpy.context.view_layer.objects.active = coat
    bpy.ops.object.join()
    coat = O["Scn_LabCoat"]
    set_mat(coat, mat("Sv_LabCoat", (0.80, 0.83, 0.85), 0.8))
    skin_to_armature(coat)
    for o in [O["Scn_Head"], O["Scn_Arms"], shirt, pants, O["Scn_Shoes"], coat]:
        normalize_all(o)
    return {o.name: (len(o.data.vertices), unweighted(o)) for o in bpy.data.objects if o.type == 'MESH'}
