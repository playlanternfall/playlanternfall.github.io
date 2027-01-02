// boxes: works out where boxes, rows, columns and grids go. A thin door to the Taffy layout library for the game's C# side.
use taffy::prelude::*;
use taffy::style::*;
use taffy::{Overflow, TaffyTree};
type Tree = TaffyTree<i64>;
type Ask = extern "C" fn(ctx: i64, kw: f32, kh: f32, awk: i32, aw: f32, ahk: i32, ah: f32, out: *mut f32);
struct Rd<'a> { b: &'a [f32], i: usize }
impl<'a> Rd<'a> {
    fn f(&mut self) -> f32 { let v = self.b[self.i]; self.i += 1; v }
    fn n(&mut self) -> i32 { self.f() as i32 }
    fn lpa(&mut self) -> LengthPercentageAuto { let k = self.n(); let v = self.f(); match k { 1 => LengthPercentageAuto::length(v), 2 => LengthPercentageAuto::percent(v), _ => LengthPercentageAuto::auto() } }
    fn lp(&mut self) -> LengthPercentage { let k = self.n(); let v = self.f(); if k == 2 { LengthPercentage::percent(v) } else { LengthPercentage::length(v) } }
    fn dim(&mut self) -> Dimension { let k = self.n(); let v = self.f(); match k { 1 => Dimension::length(v), 2 => Dimension::percent(v), _ => Dimension::auto() } }
    fn min(&mut self) -> MinTrackSizingFunction { let k = self.n(); let v = self.f(); match k { 1 => MinTrackSizingFunction::length(v), 2 => MinTrackSizingFunction::percent(v), 3 => MinTrackSizingFunction::min_content(), 4 => MinTrackSizingFunction::max_content(), _ => MinTrackSizingFunction::auto() } }
    fn max(&mut self) -> MaxTrackSizingFunction { let k = self.n(); let v = self.f(); match k { 1 => MaxTrackSizingFunction::length(v), 2 => MaxTrackSizingFunction::percent(v), 3 => MaxTrackSizingFunction::min_content(), 4 => MaxTrackSizingFunction::max_content(), 5 => MaxTrackSizingFunction::fr(v), _ => MaxTrackSizingFunction::auto() } }
    fn track(&mut self) -> TrackSizingFunction { let a = self.min(); let b = self.max(); TrackSizingFunction { min: a, max: b } }
    fn tracks(&mut self) -> Vec<GridTemplateComponent<String>> { let n = self.n(); (0..n).map(|_| { if self.n() == 0 { GridTemplateComponent::Single(self.track()) } else { let c = if self.n() == 0 { RepetitionCount::AutoFill } else { RepetitionCount::AutoFit }; let k = self.n(); let t: Vec<_> = (0..k).map(|_| self.track()).collect(); let ln = vec![vec![]; t.len() + 1]; GridTemplateComponent::Repeat(GridTemplateRepetition { count: c, tracks: t, line_names: ln }) } }).collect() }
    fn plain(&mut self) -> Vec<TrackSizingFunction> { let n = self.n(); (0..n).map(|_| self.track()).collect() }
    fn ai(&mut self) -> Option<AlignItems> { Some(match self.n() { 0 => AlignItems::Start, 1 => AlignItems::End, 2 => AlignItems::FlexStart, 3 => AlignItems::FlexEnd, 4 => AlignItems::Center, 5 => AlignItems::Baseline, 6 => AlignItems::Stretch, _ => return None }) }
    fn ac(&mut self) -> Option<AlignContent> { Some(match self.n() { 0 => AlignContent::Start, 1 => AlignContent::End, 2 => AlignContent::FlexStart, 3 => AlignContent::FlexEnd, 4 => AlignContent::Center, 5 => AlignContent::Stretch, 6 => AlignContent::SpaceBetween, 7 => AlignContent::SpaceAround, 8 => AlignContent::SpaceEvenly, _ => return None }) }
    fn place(&mut self) -> GridPlacement<String> { let k = self.n(); let v = self.f(); match k { 1 => GridPlacement::from_line_index(v as i16), 2 => GridPlacement::from_span(v as u16), _ => GridPlacement::Auto } }
    fn over(&mut self) -> Overflow { match self.n() { 1 => Overflow::Clip, 2 => Overflow::Hidden, 3 => Overflow::Scroll, _ => Overflow::Visible } }
}
fn style(b: &[f32]) -> Style {
    let mut r = Rd { b, i: 0 }; let mut s = Style::default();
    s.display = match r.n() { 1 => Display::Flex, 2 => Display::Grid, 3 => Display::None, _ => Display::Block };
    s.box_sizing = if r.n() == 1 { BoxSizing::BorderBox } else { BoxSizing::ContentBox }; s.position = if r.n() == 1 { Position::Absolute } else { Position::Relative };
    s.overflow.x = r.over(); s.overflow.y = r.over(); s.item_is_replaced = r.n() == 1; let a = r.f(); s.aspect_ratio = if a.is_nan() || a <= 0.0 { None } else { Some(a) };
    s.inset = Rect { left: r.lpa(), right: r.lpa(), top: r.lpa(), bottom: r.lpa() }; s.size = Size { width: r.dim(), height: r.dim() }; s.min_size = Size { width: r.dim(), height: r.dim() }; s.max_size = Size { width: r.dim(), height: r.dim() };
    s.margin = Rect { left: r.lpa(), right: r.lpa(), top: r.lpa(), bottom: r.lpa() }; s.padding = Rect { left: r.lp(), right: r.lp(), top: r.lp(), bottom: r.lp() };
    s.border = Rect { left: LengthPercentage::length(r.f()), right: LengthPercentage::length(r.f()), top: LengthPercentage::length(r.f()), bottom: LengthPercentage::length(r.f()) };
    s.gap = Size { width: r.lp(), height: r.lp() }; s.flex_basis = r.dim();
    s.align_items = r.ai(); s.align_self = r.ai(); s.justify_items = r.ai(); s.justify_self = r.ai(); s.align_content = r.ac(); s.justify_content = r.ac();
    s.flex_direction = match r.n() { 1 => FlexDirection::Column, 2 => FlexDirection::RowReverse, 3 => FlexDirection::ColumnReverse, _ => FlexDirection::Row }; s.flex_wrap = match r.n() { 1 => FlexWrap::Wrap, 2 => FlexWrap::WrapReverse, _ => FlexWrap::NoWrap }; s.flex_grow = r.f(); s.flex_shrink = r.f();
    s.grid_auto_flow = match r.n() { 1 => GridAutoFlow::Column, 2 => GridAutoFlow::RowDense, 3 => GridAutoFlow::ColumnDense, _ => GridAutoFlow::Row };
    s.grid_column = Line { start: r.place(), end: r.place() }; s.grid_row = Line { start: r.place(), end: r.place() };
    s.grid_template_columns = r.tracks(); s.grid_template_rows = r.tracks(); s.grid_auto_rows = r.plain(); s.grid_auto_columns = r.plain(); s
}
fn id(n: u64) -> NodeId { NodeId::from(n) }
fn room(k: i32, v: f32) -> AvailableSpace { match k { 1 => AvailableSpace::MinContent, 2 => AvailableSpace::MaxContent, _ => AvailableSpace::Definite(v) } }
fn back(a: AvailableSpace) -> (i32, f32) { match a { AvailableSpace::MinContent => (1, 0.0), AvailableSpace::MaxContent => (2, 0.0), AvailableSpace::Definite(v) => (0, v) } }
#[no_mangle] pub extern "C" fn bx_new() -> *mut Tree { let mut t: Tree = TaffyTree::new(); t.disable_rounding(); Box::into_raw(Box::new(t)) }
#[no_mangle] pub extern "C" fn bx_leaf(t: *mut Tree, ctx: i64) -> u64 { unsafe { (*t).new_leaf_with_context(Style::default(), ctx).unwrap().into() } }
#[no_mangle] pub extern "C" fn bx_style(t: *mut Tree, n: u64, p: *const f32, len: i32) { unsafe { let _ = (*t).set_style(id(n), style(std::slice::from_raw_parts(p, len as usize))); } }
#[no_mangle] pub extern "C" fn bx_kids(t: *mut Tree, n: u64, p: *const u64, len: i32) { unsafe { let k: Vec<NodeId> = if len == 0 { vec![] } else { std::slice::from_raw_parts(p, len as usize).iter().map(|x| id(*x)).collect() }; let _ = (*t).set_children(id(n), &k); } }
#[no_mangle] pub extern "C" fn bx_remove(t: *mut Tree, n: u64) { unsafe { let _ = (*t).remove(id(n)); } }
#[no_mangle] pub extern "C" fn bx_dirty(t: *mut Tree, n: u64) { unsafe { let _ = (*t).mark_dirty(id(n)); } }
#[no_mangle] pub extern "C" fn bx_run(t: *mut Tree, n: u64, wk: i32, w: f32, hk: i32, h: f32, ask: Ask) { use std::sync::atomic::Ordering::Relaxed; let was = taffy::MEASURING.swap(0, Relaxed); unsafe { let _ = (*t).compute_layout_with_measure(id(n), Size { width: room(wk, w), height: room(hk, h) }, |known, avail, _, ctx, _| { let Some(c) = ctx else { return Size::ZERO }; let (ak, aw) = back(avail.width); let (bk, ah) = back(avail.height); let mut o = [0f32; 2]; ask(*c, known.width.unwrap_or(f32::NAN), known.height.unwrap_or(f32::NAN), ak, aw, bk, ah, o.as_mut_ptr()); Size { width: o[0], height: o[1] } }); } taffy::MEASURING.store(was, Relaxed); }
/// x y w h, border l r t b, padding l r t b, margin l r t b, content w h
#[no_mangle] pub extern "C" fn bx_where(t: *mut Tree, n: u64, o: *mut f32) { unsafe { let l = (*t).layout(id(n)).unwrap(); let v = [l.location.x, l.location.y, l.size.width, l.size.height, l.border.left, l.border.right, l.border.top, l.border.bottom, l.padding.left, l.padding.right, l.padding.top, l.padding.bottom, l.margin.left, l.margin.right, l.margin.top, l.margin.bottom, l.content_size.width, l.content_size.height]; std::ptr::copy_nonoverlapping(v.as_ptr(), o, v.len()); } }
