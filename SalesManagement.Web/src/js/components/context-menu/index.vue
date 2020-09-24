<template lang="html">
    <div ref="contextMenu" @contextmenu.prevent @mousewheel.prevent @click.prevent :id="id" :style="{'display': visible ? 'block' : 'none', 'top': (top || 0) + 'px', 'left': (left || 0) + 'px' }" class="context-menu-container">
        <div style="background-color:transparent" class="context open">
            <div role="menu" class="context-menu" v-bind:class="{'context-menu-right': align==='right', 'context-menu-left': align==='left'}">
                <slot></slot>
            </div>
        </div>
    </div>
</template>
<script src="./index.js"></script>